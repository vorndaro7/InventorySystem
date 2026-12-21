using System;
using System.Collections.Generic;

namespace Inventory_System.Models;

public partial class PurchaseOrder
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public int SupplierId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public string Status { get; set; } = null!;

    public bool StockApplied { get; set; }

    public DateTime OrderDate { get; set; }

    public DateTime ExpectedDate { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
