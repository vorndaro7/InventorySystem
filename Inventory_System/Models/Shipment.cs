namespace Inventory_System.Models;

public class Shipment
{
    public int Id { get; set; }

    public string ShipmentNumber { get; set; } = string.Empty;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    public string Status { get; set; } = string.Empty;

    public string Destination { get; set; } = string.Empty;

    public DateTime ShippedAt { get; set; }

    public DateTime ExpectedDelivery { get; set; }
}
