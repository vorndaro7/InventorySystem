using System;
using System.Collections.Generic;

namespace Inventory_System.Models;

public partial class StockTransaction
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string TransactionType { get; set; } = null!;

    public int Quantity { get; set; }

    public string? Notes { get; set; }

    public string? UserId { get; set; }

    public DateTime TransactionDate { get; set; }

    public virtual Product Product { get; set; } = null!;
}
