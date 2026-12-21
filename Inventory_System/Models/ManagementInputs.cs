using System.ComponentModel.DataAnnotations;

namespace Inventory_System.Models;

public sealed class WarehouseInput
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Address { get; set; }
}

public sealed class ProductInput
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Sku { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "10000000", ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Units { get; set; }

    [Range(0, int.MaxValue)]
    public int LowStockThreshold { get; set; }

    public int? CategoryId { get; set; }

    public int? SupplierId { get; set; }

    [Required, StringLength(100)]
    public string Location { get; set; } = string.Empty;

    [Required, RegularExpression("^(headphones|dress|bag|speaker|shirt|food)$")]
    public string Icon { get; set; } = "shirt";
}

public sealed class CategoryInput
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }
}

public sealed class SupplierInput
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress, StringLength(150)]
    public string? ContactEmail { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }
}

public sealed class CustomerInput
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }
}

public sealed class PurchaseOrderInput : IValidatableObject
{
    [Required, StringLength(32)]
    public string OrderNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }

    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.01", "10000000", ParseLimitsInInvariantCulture = true)]
    public decimal UnitCost { get; set; }

    [Required, RegularExpression("^(Pending|Approved|In transit|Received)$")]
    public string Status { get; set; } = "Pending";

    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime ExpectedDate { get; set; } = DateTime.Today.AddDays(7);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpectedDate.Date < OrderDate.Date)
        {
            yield return new ValidationResult("Expected date cannot be before the order date.", [nameof(ExpectedDate)]);
        }
    }
}

public sealed class ShipmentInput : IValidatableObject
{
    [Required, StringLength(32)]
    public string ShipmentNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required, RegularExpression("^(Preparing|In transit|Delivered)$")]
    public string Status { get; set; } = "Preparing";

    [Required, StringLength(150)]
    public string Destination { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime ShippedAt { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime ExpectedDelivery { get; set; } = DateTime.Today.AddDays(3);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpectedDelivery.Date < ShippedAt.Date)
        {
            yield return new ValidationResult("Expected delivery cannot be before the ship date.", [nameof(ExpectedDelivery)]);
        }
    }
}

public sealed class CashTransactionInput
{
    [Required, RegularExpression("^(Income|Expense)$")]
    public string Type { get; set; } = "Income";

    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; set; }

    [Required, StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [StringLength(40)]
    public string? Reference { get; set; }

    [DataType(DataType.Date)]
    public DateTime TransactionDate { get; set; } = DateTime.Today;
}
