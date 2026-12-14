using System.Globalization;
using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

public class ShipmentsController : CrudControllerBase
{
    public ShipmentsController(ApplicationDbContext context) : base(context)
    {
    }

    [HttpGet]
    public Task<IActionResult> Create() => FormAsync(new ShipmentInput(), null);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ShipmentInput input)
    {
        await ValidateInputAsync(input);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, null);
        }

        Context.Shipments.Add(ToEntity(input));
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Shipment added.";
        return RedirectToAction("Shipments", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var shipment = await Context.Shipments.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (shipment is null)
        {
            return NotFound();
        }

        return await FormAsync(ToInput(shipment), id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ShipmentInput input)
    {
        var shipment = await Context.Shipments.FirstOrDefaultAsync(item => item.Id == id);
        if (shipment is null)
        {
            return NotFound();
        }

        await ValidateInputAsync(input, id);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, id);
        }

        shipment.ShipmentNumber = input.ShipmentNumber.Trim();
        shipment.ProductId = input.ProductId;
        shipment.Quantity = input.Quantity;
        shipment.Status = input.Status;
        shipment.Destination = input.Destination.Trim();
        shipment.ShippedAt = input.ShippedAt.Date;
        shipment.ExpectedDelivery = input.ExpectedDelivery.Date;
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Shipment updated.";
        return RedirectToAction("Shipments", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var shipment = await Context.Shipments.FirstOrDefaultAsync(item => item.Id == id);
        if (shipment is null)
        {
            return NotFound();
        }

        Context.Shipments.Remove(shipment);
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Shipment deleted.";
        return RedirectToAction("Shipments", "Home");
    }

    private async Task ValidateInputAsync(ShipmentInput input, int? currentId = null)
    {
        input.ShipmentNumber = (input.ShipmentNumber ?? string.Empty).Trim();
        if (await Context.Shipments.AnyAsync(shipment => shipment.Id != currentId && shipment.ShipmentNumber == input.ShipmentNumber))
        {
            ModelState.AddModelError(nameof(input.ShipmentNumber), "A shipment with this number already exists.");
        }

        if (!await Context.Products.AnyAsync(product => product.Id == input.ProductId))
        {
            ModelState.AddModelError(nameof(input.ProductId), "Select a valid product.");
        }
    }

    private async Task<IActionResult> FormAsync(ShipmentInput input, int? id)
    {
        var products = await Context.Products.AsNoTracking().OrderBy(item => item.Name).ToListAsync();

        return await RenderFormAsync(
            id.HasValue ? "Edit shipment" : "Add shipment",
            "Record the shipped product, destination, status, and expected delivery date.",
            "Shipments",
            id.HasValue ? nameof(Edit) : nameof(Create),
            "Home",
            "Shipments",
            "Shipments",
            [
                TextField(nameof(input.ShipmentNumber), "Shipment number", input.ShipmentNumber, required: true),
                SelectField(nameof(input.ProductId), "Product", input.ProductId == 0 ? null : input.ProductId.ToString(CultureInfo.InvariantCulture), products.Select(item => new CrudOption(item.Id.ToString(CultureInfo.InvariantCulture), $"{item.Name} ({item.Sku})")).ToList(), required: true),
                TextField(nameof(input.Quantity), "Quantity", input.Quantity.ToString(CultureInfo.InvariantCulture), required: true, type: "number", step: "1", minimum: "1"),
                SelectField(nameof(input.Status), "Status", input.Status, new[] { "Preparing", "In transit", "Delivered" }.Select(value => new CrudOption(value, value)).ToList(), required: true),
                TextField(nameof(input.Destination), "Destination", input.Destination, required: true),
                TextField(nameof(input.ShippedAt), "Ship date", input.ShippedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), required: true, type: "date"),
                TextField(nameof(input.ExpectedDelivery), "Expected delivery", input.ExpectedDelivery.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), required: true, type: "date")
            ],
            id);
    }

    private static Shipment ToEntity(ShipmentInput input)
    {
        return new Shipment
        {
            ShipmentNumber = input.ShipmentNumber.Trim(),
            ProductId = input.ProductId,
            Quantity = input.Quantity,
            Status = input.Status,
            Destination = input.Destination.Trim(),
            ShippedAt = input.ShippedAt.Date,
            ExpectedDelivery = input.ExpectedDelivery.Date
        };
    }

    private static ShipmentInput ToInput(Shipment shipment)
    {
        return new ShipmentInput
        {
            ShipmentNumber = shipment.ShipmentNumber,
            ProductId = shipment.ProductId,
            Quantity = shipment.Quantity,
            Status = shipment.Status,
            Destination = shipment.Destination,
            ShippedAt = shipment.ShippedAt,
            ExpectedDelivery = shipment.ExpectedDelivery
        };
    }
}
