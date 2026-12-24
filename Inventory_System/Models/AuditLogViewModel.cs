namespace Inventory_System.Models;

public sealed class AuditLogViewModel
{
    public List<AuditLogRowViewModel> Rows { get; init; } = [];
    public List<string> Entities { get; init; } = [];
    public string? Entity { get; init; }
    public string? Action { get; init; }
    public string? User { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public int Page { get; init; }
    public int PageCount { get; init; }
}

public sealed class AuditLogRowViewModel
{
    public AuditLog Log { get; init; } = new();
    public string ActionTone { get; init; } = "success";
    public List<string> VisibleChanges { get; init; } = [];
    public int MoreChanges { get; init; }
    public string FullChangesText { get; init; } = string.Empty;
}
