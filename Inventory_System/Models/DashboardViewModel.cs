namespace Inventory_System.Models;

public sealed class DashboardViewModel
{
    public List<Product> Products { get; init; } = [];

    public int TotalProducts { get; init; }

    public int InStockProducts { get; init; }

    public int LowStockProducts { get; init; }

    public int OutOfStockProducts { get; init; }

    public int InStockPercent { get; init; }

    public int LowStockPercent { get; init; }

    public int OutOfStockPercent { get; init; }

    public List<Product> LowStockAlerts { get; init; } = [];

    public int MoreLowStockAlerts { get; init; }

    public HeaderUserViewModel HeaderUser { get; init; } = new();

    public string InStockDonutLabel => $"{InStockPercent}% in stock";

    public string LowStockDonutLabel => $"{LowStockPercent}% low stock";

    public string OutOfStockDonutLabel => $"{OutOfStockPercent}% out of stock";
}
