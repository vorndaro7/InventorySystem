namespace Inventory_System.Models;

public class CashTransaction
{
    public int Id { get; set; }

    public string Type { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;

    public string? Reference { get; set; }

    public DateTime TransactionDate { get; set; }
}
