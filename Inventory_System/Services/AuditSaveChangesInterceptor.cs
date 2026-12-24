using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Inventory_System.Services;

public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private static readonly HashSet<string> ExcludedFields = new(StringComparer.Ordinal)
    {
        "Units", "UpdatedAt", "CreatedAt", "StockApplied"
    };

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditSaveChangesInterceptor> _logger;
    private List<PendingAudit>? _pending;

    public AuditSaveChangesInterceptor(IHttpContextAccessor httpContextAccessor, ILogger<AuditSaveChangesInterceptor> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        CapturePending(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        CapturePending(eventData.Context);
        return ValueTask.FromResult(result);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        WritePending(eventData.Context, TakePending());
        return result;
    }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        await WritePendingAsync(eventData.Context, TakePending(), cancellationToken);
        return result;
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData) => _pending = null;

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        _pending = null;
        return Task.CompletedTask;
    }

    public override void SaveChangesCanceled(DbContextEventData eventData) => _pending = null;

    public override Task SaveChangesCanceledAsync(DbContextEventData eventData, CancellationToken cancellationToken = default)
    {
        _pending = null;
        return Task.CompletedTask;
    }

    private void CapturePending(DbContext? context)
    {
        _pending = [];
        if (context is null)
        {
            return;
        }

        var user = _httpContextAccessor.HttpContext?.User;
        var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        var userName = user?.FindFirstValue(ClaimTypes.Email);
        foreach (var entry in context.ChangeTracker.Entries())
        {
            var action = entry.State switch
            {
                EntityState.Added => "Created",
                EntityState.Modified => "Updated",
                EntityState.Deleted => "Deleted",
                _ => null
            };
            if (action is null || !IsAuditedEntity(entry.Entity))
            {
                continue;
            }

            var fields = CaptureFields(entry, action);
            if (action == "Updated" && fields.Count == 0)
            {
                continue;
            }

            _pending.Add(new PendingAudit(entry.Entity, action, entry.Metadata.ClrType.Name, GetEntityLabel(entry.Entity), userId, userName, fields));
        }
    }

    private static List<PendingField> CaptureFields(EntityEntry entry, string action)
    {
        var fields = new List<PendingField>();
        foreach (var property in entry.Properties)
        {
            if (property.Metadata.IsShadowProperty() || ExcludedFields.Contains(property.Metadata.Name))
            {
                continue;
            }

            if (action == "Updated" && !property.IsModified)
            {
                continue;
            }

            var oldValue = action is "Updated" or "Deleted" ? FormatValue(property.OriginalValue) : null;
            var newValue = action is "Created" or "Updated" ? FormatValue(property.CurrentValue) : null;
            if (action == "Updated" && string.Equals(oldValue, newValue, StringComparison.Ordinal))
            {
                continue;
            }

            fields.Add(new PendingField(property.Metadata.Name, oldValue, newValue));
        }

        return fields;
    }

    private static bool IsAuditedEntity(object entity) => entity is Product or Category or Supplier or Customer or Warehouse or PurchaseOrder or Shipment or CashTransaction;

    private static string GetEntityLabel(object entity)
    {
        var label = entity switch
        {
            Product product => $"{product.Name} ({product.Sku})",
            Category category => category.Name,
            Supplier supplier => supplier.Name,
            Customer customer => customer.Name,
            Warehouse warehouse => warehouse.Name,
            PurchaseOrder order => order.OrderNumber,
            Shipment shipment => shipment.ShipmentNumber,
            CashTransaction transaction => BuildCashLabel(transaction),
            _ => entity.GetType().Name
        };
        return Truncate(label, 200);
    }

    private static string BuildCashLabel(CashTransaction transaction)
    {
        var detail = string.IsNullOrWhiteSpace(transaction.Reference) ? transaction.Description : transaction.Reference;
        return string.IsNullOrWhiteSpace(detail) ? transaction.Type : $"{transaction.Type} {detail}";
    }

    private static int? GetEntityId(object entity)
    {
        var value = entity.GetType().GetProperty("Id")?.GetValue(entity);
        return value is int id ? id : null;
    }

    private static string? ReadAddedValue(object entity, string fieldName)
    {
        var value = entity.GetType().GetProperty(fieldName)?.GetValue(entity);
        return FormatValue(value);
    }

    private static string? FormatValue(object? value) => value switch
    {
        null => null,
        DateTime dateTime => dateTime.ToString("O", CultureInfo.InvariantCulture),
        DateTimeOffset dateTimeOffset => dateTimeOffset.ToString("O", CultureInfo.InvariantCulture),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString()
    };

    private static string Truncate(string value, int maximumLength) => value.Length <= maximumLength ? value : value[..maximumLength];

    private List<PendingAudit> TakePending()
    {
        var pending = _pending ?? [];
        _pending = null;
        return pending;
    }

    private void WritePending(DbContext? context, List<PendingAudit> pending)
    {
        if (context is not ApplicationDbContext dbContext || pending.Count == 0)
        {
            return;
        }

        try
        {
            dbContext.AuditLogs.AddRange(CreateAuditLogs(pending));
            dbContext.SaveChanges();
        }
        catch (Exception exception)
        {
            DetachFailedAuditLogs(dbContext);
            _logger.LogError(exception, "Could not write audit log entries after the original save succeeded.");
        }
    }

    private async Task WritePendingAsync(DbContext? context, List<PendingAudit> pending, CancellationToken cancellationToken)
    {
        if (context is not ApplicationDbContext dbContext || pending.Count == 0)
        {
            return;
        }

        try
        {
            await dbContext.AuditLogs.AddRangeAsync(CreateAuditLogs(pending), cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            DetachFailedAuditLogs(dbContext);
            _logger.LogError(exception, "Could not write audit log entries after the original save succeeded.");
        }
    }

    private static List<AuditLog> CreateAuditLogs(IEnumerable<PendingAudit> pending)
    {
        return pending.Select(item => new AuditLog
        {
            CreatedAt = DateTime.Now,
            UserId = item.UserId,
            UserName = item.UserName,
            Action = item.Action,
            EntityName = item.EntityName,
            EntityId = GetEntityId(item.Entity),
            EntityLabel = Truncate(GetEntityLabel(item.Entity), 200),
            Changes = JsonSerializer.Serialize(item.Fields.Select(field => new AuditChange
            {
                Field = field.Name,
                Old = field.OldValue,
                New = item.Action == "Created" ? ReadAddedValue(item.Entity, field.Name) : field.NewValue
            }))
        }).ToList();
    }

    private static void DetachFailedAuditLogs(ApplicationDbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries<AuditLog>().Where(entry => entry.State == EntityState.Added).ToList())
        {
            entry.State = EntityState.Detached;
        }
    }

    private sealed record PendingAudit(object Entity, string Action, string EntityName, string EntityLabel, string? UserId, string? UserName, List<PendingField> Fields);

    private sealed record PendingField(string Name, string? OldValue, string? NewValue);

    private sealed class AuditChange
    {
        [JsonPropertyName("field")]
        public string Field { get; init; } = string.Empty;

        [JsonPropertyName("old")]
        public string? Old { get; init; }

        [JsonPropertyName("new")]
        public string? New { get; init; }
    }
}
