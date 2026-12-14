namespace Inventory_System.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Units { get; set; }

    public int LowStockThreshold { get; set; }

    public int? CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();

    public string Location { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string Status => Units == 0 ? "Out of stock" : Units <= LowStockThreshold ? "Low stock" : "In stock";

    public string Tone => Units == 0 ? "danger" : Units <= LowStockThreshold ? "warning" : "success";
}
