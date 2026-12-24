using System.Globalization;
using System.Security.Claims;
using Inventory_System.Models;
using Inventory_System.Services;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Inventory_System.Controllers;

[Authorize(Policy = "AdminOnly")]
public class ShipmentsController : CrudControllerBase
{
    private readonly IStockService _stockService;
    private readonly ILogger<ShipmentsController> _logger;

    public ShipmentsController(ApplicationDbContext context, IStockService stockService, ILogger<ShipmentsController> logger) : base(context)
    {
        _stockService = stockService;
        _logger = logger;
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

        var shipment = ToEntity(input);
        Context.Shipments.Add(shipment);
        if (shipment.Status != "Preparing")
        {
            shipment.StockApplied = true;
            try { await _stockService.ApplyAsync(shipment.ProductId, shipment.Quantity, $"Shipment {shipment.ShipmentNumber}", User.FindFirstValue(ClaimTypes.NameIdentifier), new StockOut()); }
            catch (InvalidOperationException) { ModelState.AddModelError(string.Empty, "There is not enough stock for this shipment."); return await FormAsync(input, null); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not create shipment {ShipmentNumber} with its stock movement.", shipment.ShipmentNumber); ModelState.AddModelError(string.Empty, "Could not save the shipment and its stock movement."); return await FormAsync(input, null); }
        }
        else
        {
            try { await Context.SaveChangesAsync(); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not create shipment {ShipmentNumber}.", shipment.ShipmentNumber); ModelState.AddModelError(string.Empty, "Could not save. This shipment number may already exist."); return await FormAsync(input, null); }
        }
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

        if (shipment.StockApplied && shipment.Status != "In transit")
        {
            TempData["Notice"] = "Delivered shipments are final. Correct stock with a stock adjustment.";
            return RedirectToAction("Shipments", "Home");
        }

        return await FormAsync(ToInput(shipment), id, shipment.StockApplied);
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

        if (shipment.StockApplied)
        {
            if (shipment.Status != "In transit" || input.Status != "Delivered")
            {
                TempData["Notice"] = shipment.Status == "Delivered"
                    ? "Delivered shipments are final. Correct stock with a stock adjustment."
                    : "A shipped shipment can only move from In transit to Delivered.";
                return RedirectToAction("Shipments", "Home");
            }

            shipment.Status = "Delivered";
            try { await Context.SaveChangesAsync(); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not deliver shipment {ShipmentId}.", id); TempData["Notice"] = "Could not update this shipment. Please try again."; return RedirectToAction("Shipments", "Home"); }
            TempData["Notice"] = "Shipment delivered.";
            return RedirectToAction("Shipments", "Home");
        }

        await ValidateInputAsync(input, id);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, id);
        }

        var wasStockApplied = shipment.StockApplied;
        shipment.ShipmentNumber = input.ShipmentNumber.Trim();
        shipment.ProductId = input.ProductId;
        shipment.Quantity = input.Quantity;
        shipment.Status = input.Status;
        shipment.Destination = input.Destination.Trim();
        shipment.ShippedAt = input.ShippedAt.Date;
        shipment.ExpectedDelivery = input.ExpectedDelivery.Date;
        if (shipment.Status != "Preparing" && !wasStockApplied)
        {
            shipment.StockApplied = true;
            try { await _stockService.ApplyAsync(shipment.ProductId, shipment.Quantity, $"Shipment {shipment.ShipmentNumber}", User.FindFirstValue(ClaimTypes.NameIdentifier), new StockOut()); }
            catch (InvalidOperationException) { ModelState.AddModelError(string.Empty, "There is not enough stock for this shipment."); return await FormAsync(input, id); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not update shipment {ShipmentId} with its stock movement.", id); ModelState.AddModelError(string.Empty, "Could not save the shipment and its stock movement."); return await FormAsync(input, id); }
        }
        else
        {
            try { await Context.SaveChangesAsync(); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not update shipment {ShipmentId}.", id); ModelState.AddModelError(string.Empty, "Could not save. This shipment number may already exist."); return await FormAsync(input, id); }
        }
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

        if (shipment.StockApplied || shipment.Status != "Preparing")
        {
            TempData["Notice"] = "This shipment cannot be deleted. Correct stock with a stock adjustment.";
            return RedirectToAction("Shipments", "Home");
        }

        Context.Shipments.Remove(shipment);
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not delete shipment {ShipmentId}.", id); TempData["Notice"] = "Could not delete this shipment."; return RedirectToAction("Shipments", "Home"); }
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

    private async Task<IActionResult> FormAsync(ShipmentInput input, int? id, bool stockApplied = false)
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
                TextField(nameof(input.ShipmentNumber), "Shipment number", input.ShipmentNumber, required: true, readOnly: stockApplied),
                SelectField(nameof(input.ProductId), "Product", input.ProductId == 0 ? null : input.ProductId.ToString(CultureInfo.InvariantCulture), products.Select(item => new CrudOption(item.Id.ToString(CultureInfo.InvariantCulture), $"{item.Name} ({item.Sku})")).ToList(), required: true, readOnly: stockApplied),
                TextField(nameof(input.Quantity), "Quantity", input.Quantity.ToString(CultureInfo.InvariantCulture), required: true, type: "number", step: "1", minimum: "1", readOnly: stockApplied),
                SelectField(nameof(input.Status), "Status", input.Status, (stockApplied ? new[] { "In transit", "Delivered" } : new[] { "Preparing", "In transit", "Delivered" }).Select(value => new CrudOption(value, value)).ToList(), required: true),
                TextField(nameof(input.Destination), "Destination", input.Destination, required: true, readOnly: stockApplied),
                TextField(nameof(input.ShippedAt), "Ship date", input.ShippedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), required: true, type: "date", readOnly: stockApplied),
                TextField(nameof(input.ExpectedDelivery), "Expected delivery", input.ExpectedDelivery.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), required: true, type: "date", readOnly: stockApplied)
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
