using System;
using System.Collections.Generic;

namespace Inventory_System.Models;

public partial class Shipment
{
    public int Id { get; set; }

    public string ShipmentNumber { get; set; } = null!;

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public string Status { get; set; } = null!;

    public bool StockApplied { get; set; }

    public string Destination { get; set; } = null!;

    public DateTime ShippedAt { get; set; }

    public DateTime ExpectedDelivery { get; set; }

    public virtual Product Product { get; set; } = null!;
}
