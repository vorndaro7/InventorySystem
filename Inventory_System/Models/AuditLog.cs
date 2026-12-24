namespace Inventory_System.Models;

public sealed class AuditLog
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public string Action { get; set; } = string.Empty;

    public string EntityName { get; set; } = string.Empty;

    public int? EntityId { get; set; }

    public string EntityLabel { get; set; } = string.Empty;

    public string? Changes { get; set; }
}
