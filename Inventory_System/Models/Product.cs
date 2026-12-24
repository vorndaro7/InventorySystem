using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;

namespace Inventory_System.Models;

public partial class Product
{
    public static readonly Expression<Func<Product, bool>> LowStockAlertRule = product => product.Units <= product.LowStockThreshold;

    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public decimal Price { get; set; }

    // The database column is stock_quantity; the application uses Units.
    public int Units { get; private set; }

    public void Apply(int quantity)
    {
        var nextUnits = Units + quantity;
        if (nextUnits < 0)
        {
            throw new InvalidOperationException("Stock cannot go below zero.");
        }

        Units = nextUnits;
    }

    public int LowStockThreshold { get; set; }

    public int? CategoryId { get; set; }

    public int? SupplierId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string Location { get; set; } = null!;

    public string Icon { get; set; } = null!;

    public virtual Category? Category { get; set; }

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();

    public virtual ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();

    public virtual Supplier? Supplier { get; set; }

    [NotMapped]
    public string Status => Units == 0 ? "Out of stock" : Units <= LowStockThreshold ? "Low stock" : "In stock";

    [NotMapped]
    public string Tone => Units == 0 ? "danger" : Units <= LowStockThreshold ? "warning" : "success";
}
