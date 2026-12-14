namespace Inventory_System.Models;

public sealed class WorkspacePageViewModel
{
    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string TableTitle { get; init; } = "Records";

    public string? ResourceController { get; init; }

    public string? Note { get; init; }

    public string EmptyMessage { get; init; } = string.Empty;

    public string[] Columns { get; init; } = [];

    public List<WorkspaceRow> Rows { get; init; } = [];

    public List<WorkspaceMetric> Metrics { get; init; } = [];
}

public sealed record WorkspaceMetric(string Label, string Value, string Detail);

public sealed record WorkspaceRow(int? Id, string[] Cells);
