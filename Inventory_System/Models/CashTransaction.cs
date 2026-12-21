using System;
using System.Collections.Generic;

namespace Inventory_System.Models;

public partial class CashTransaction
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Description { get; set; } = null!;

    public string? Reference { get; set; }

    public DateTime TransactionDate { get; set; }
}
