namespace Inventory_System.Models;

public sealed class StockHistoryViewModel
{
    public List<StockTransaction> Transactions { get; init; } = [];
    public List<Product> Products { get; init; } = [];
    public Dictionary<string, string?> UserEmails { get; init; } = new();
    public int? ProductId { get; init; }
    public string? Type { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public int Page { get; init; }
    public int PageCount { get; init; }
    public int PageSize { get; init; } = 20;
}
