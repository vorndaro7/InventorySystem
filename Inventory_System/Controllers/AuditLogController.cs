using System.Text.Json;
using System.Text.Json.Serialization;
using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

[Authorize(Policy = "AdminOnly")]
public sealed class AuditLogController : Controller
{
    private static readonly string[] AuditedEntities =
    [
        "Product", "Category", "Supplier", "Customer", "Warehouse", "PurchaseOrder", "Shipment", "CashTransaction", "User"
    ];

    private readonly ApplicationDbContext _context;

    public AuditLogController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Index(string? entity, string? action, string? user, DateTime? from, DateTime? to, int page = 1)
    {
        const int pageSize = 20;
        page = Math.Max(1, page);
        entity = AuditedEntities.Contains(entity, StringComparer.Ordinal) ? entity : null;
        action = action is "Created" or "Updated" or "Deleted" ? action : null;
        user = string.IsNullOrWhiteSpace(user) ? null : user.Trim();

        var query = _context.AuditLogs.AsNoTracking().AsQueryable();
        if (entity is not null) query = query.Where(log => log.EntityName == entity);
        if (action is not null) query = query.Where(log => log.Action == action);
        if (user is not null) query = query.Where(log => log.UserName != null && log.UserName.Contains(user));
        if (from.HasValue) query = query.Where(log => log.CreatedAt >= from.Value.Date);
        if (to.HasValue) query = query.Where(log => log.CreatedAt < to.Value.Date.AddDays(1));

        var total = await query.CountAsync();
        var pageCount = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, pageCount);
        var logs = await query.OrderByDescending(log => log.CreatedAt)
            .ThenByDescending(log => log.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewData["ActiveNav"] = "AuditLog";
        ViewData["ProductCount"] = await _context.Products.CountAsync();
        return View(new AuditLogViewModel
        {
            Rows = logs.Select(ToRowViewModel).ToList(),
            Entities = AuditedEntities.ToList(),
            Entity = entity,
            Action = action,
            User = user,
            From = from,
            To = to,
            Page = page,
            PageCount = pageCount
        });
    }

    private static AuditLogRowViewModel ToRowViewModel(AuditLog log)
    {
        var changes = ParseChanges(log.Changes);
        var lines = changes
            .Where(change => change is not null && !string.IsNullOrWhiteSpace(change.Field))
            .Select(change => $"{change!.Field}: {change.Old ?? "—"} → {change.New ?? "—"}")
            .ToList();
        return new AuditLogRowViewModel
        {
            Log = log,
            ActionTone = log.Action switch { "Updated" => "warning", "Deleted" => "danger", _ => "success" },
            VisibleChanges = lines.Take(3).ToList(),
            MoreChanges = Math.Max(0, lines.Count - 3),
            FullChangesText = string.Join(Environment.NewLine, lines)
        };
    }

    private static List<AuditChangeValue?> ParseChanges(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<AuditChangeValue?>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private sealed class AuditChangeValue
    {
        [JsonPropertyName("field")]
        public string? Field { get; init; }

        [JsonPropertyName("old")]
        public string? Old { get; init; }

        [JsonPropertyName("new")]
        public string? New { get; init; }
    }
}
