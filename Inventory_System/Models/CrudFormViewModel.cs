namespace Inventory_System.Models;

public sealed class CrudFormViewModel
{
    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Controller { get; init; } = string.Empty;

    public string PostAction { get; init; } = string.Empty;

    public string BackController { get; init; } = "Home";

    public string BackAction { get; init; } = "Index";

    public int? RouteId { get; init; }

    public List<CrudField> Fields { get; init; } = [];
}

public sealed class CrudField
{
    public string Name { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;

    public string Type { get; init; } = "text";

    public string? Value { get; init; }

    public bool Required { get; init; }

    public bool ReadOnly { get; init; }

    public string? Step { get; init; }

    public string? Minimum { get; init; }

    public List<CrudOption> Options { get; init; } = [];
}

public sealed record CrudOption(string Value, string Label);
