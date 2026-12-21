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
public class PurchaseOrdersController : CrudControllerBase
{
    private readonly IStockService _stockService;
    private readonly ILogger<PurchaseOrdersController> _logger;

    public PurchaseOrdersController(ApplicationDbContext context, IStockService stockService, ILogger<PurchaseOrdersController> logger) : base(context)
    {
        _stockService = stockService;
        _logger = logger;
    }

    [HttpGet]
    public Task<IActionResult> Create() => FormAsync(new PurchaseOrderInput(), null);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseOrderInput input)
    {
        await ValidateInputAsync(input);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, null);
        }

        var order = ToEntity(input);
        Context.PurchaseOrders.Add(order);
        if (order.Status == "Received")
        {
            order.StockApplied = true;
            try { await _stockService.ApplyAsync(order.ProductId, order.Quantity, $"Purchase order {order.OrderNumber}", User.FindFirstValue(ClaimTypes.NameIdentifier), new StockIn()); }
            catch (InvalidOperationException) { ModelState.AddModelError(string.Empty, "Could not receive this order because the stock movement is invalid."); return await FormAsync(input, null); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not receive purchase order {OrderNumber}.", order.OrderNumber); ModelState.AddModelError(string.Empty, "Could not save the purchase order and its stock movement."); return await FormAsync(input, null); }
        }
        else
        {
            try { await Context.SaveChangesAsync(); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not create purchase order {OrderNumber}.", order.OrderNumber); ModelState.AddModelError(string.Empty, "Could not save. This order number may already exist."); return await FormAsync(input, null); }
        }
        TempData["Notice"] = "Purchase order added.";
        return RedirectToAction("PurchaseOrders", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var order = await Context.PurchaseOrders.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        if (order.StockApplied)
        {
            TempData["Notice"] = "This received order cannot be changed. Correct stock with a stock adjustment.";
            return RedirectToAction("PurchaseOrders", "Home");
        }

        return await FormAsync(ToInput(order), id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PurchaseOrderInput input)
    {
        var order = await Context.PurchaseOrders.FirstOrDefaultAsync(item => item.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        if (order.StockApplied)
        {
            TempData["Notice"] = "This received order cannot be changed. Correct stock with a stock adjustment.";
            return RedirectToAction("PurchaseOrders", "Home");
        }

        await ValidateInputAsync(input, id);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, id);
        }

        var wasStockApplied = order.StockApplied;
        order.OrderNumber = input.OrderNumber.Trim();
        order.SupplierId = input.SupplierId;
        order.ProductId = input.ProductId;
        order.Quantity = input.Quantity;
        order.UnitCost = input.UnitCost;
        order.Status = input.Status;
        order.OrderDate = input.OrderDate.Date;
        order.ExpectedDate = input.ExpectedDate.Date;
        if (order.Status == "Received" && !wasStockApplied)
        {
            order.StockApplied = true;
            try { await _stockService.ApplyAsync(order.ProductId, order.Quantity, $"Purchase order {order.OrderNumber}", User.FindFirstValue(ClaimTypes.NameIdentifier), new StockIn()); }
            catch (InvalidOperationException) { ModelState.AddModelError(string.Empty, "Could not receive this order because the stock movement is invalid."); return await FormAsync(input, id); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not receive purchase order {OrderId}.", id); ModelState.AddModelError(string.Empty, "Could not save the purchase order and its stock movement."); return await FormAsync(input, id); }
        }
        else
        {
            try { await Context.SaveChangesAsync(); }
            catch (DbUpdateException exception) { _logger.LogError(exception, "Could not update purchase order {OrderId}.", id); ModelState.AddModelError(string.Empty, "Could not save. This order number may already exist."); return await FormAsync(input, id); }
        }
        TempData["Notice"] = "Purchase order updated.";
        return RedirectToAction("PurchaseOrders", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await Context.PurchaseOrders.FirstOrDefaultAsync(item => item.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        if (order.StockApplied)
        {
            TempData["Notice"] = "This received order cannot be deleted. Correct stock with a stock adjustment.";
            return RedirectToAction("PurchaseOrders", "Home");
        }

        Context.PurchaseOrders.Remove(order);
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not delete purchase order {OrderId}.", id); TempData["Notice"] = "Could not delete this purchase order."; return RedirectToAction("PurchaseOrders", "Home"); }
        TempData["Notice"] = "Purchase order deleted.";
        return RedirectToAction("PurchaseOrders", "Home");
    }

    private async Task ValidateInputAsync(PurchaseOrderInput input, int? currentId = null)
    {
        input.OrderNumber = (input.OrderNumber ?? string.Empty).Trim();
        if (await Context.PurchaseOrders.AnyAsync(order => order.Id != currentId && order.OrderNumber == input.OrderNumber))
        {
            ModelState.AddModelError(nameof(input.OrderNumber), "A purchase order with this number already exists.");
        }

        if (!await Context.Suppliers.AnyAsync(supplier => supplier.Id == input.SupplierId))
        {
            ModelState.AddModelError(nameof(input.SupplierId), "Select a valid supplier.");
        }

        if (!await Context.Products.AnyAsync(product => product.Id == input.ProductId))
        {
            ModelState.AddModelError(nameof(input.ProductId), "Select a valid product.");
        }
    }

    private async Task<IActionResult> FormAsync(PurchaseOrderInput input, int? id)
    {
        var suppliers = await Context.Suppliers.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
        var products = await Context.Products.AsNoTracking().OrderBy(item => item.Name).ToListAsync();

        return await RenderFormAsync(
            id.HasValue ? "Edit purchase order" : "Add purchase order",
            "Choose a supplier and product, then enter the order quantity and dates.",
            "PurchaseOrders",
            id.HasValue ? nameof(Edit) : nameof(Create),
            "Home",
            "PurchaseOrders",
            "PurchaseOrders",
            [
                TextField(nameof(input.OrderNumber), "Order number", input.OrderNumber, required: true),
                SelectField(nameof(input.SupplierId), "Supplier", input.SupplierId == 0 ? null : input.SupplierId.ToString(CultureInfo.InvariantCulture), suppliers.Select(item => new CrudOption(item.Id.ToString(CultureInfo.InvariantCulture), item.Name)).ToList(), required: true),
                SelectField(nameof(input.ProductId), "Product", input.ProductId == 0 ? null : input.ProductId.ToString(CultureInfo.InvariantCulture), products.Select(item => new CrudOption(item.Id.ToString(CultureInfo.InvariantCulture), $"{item.Name} ({item.Sku})")).ToList(), required: true),
                TextField(nameof(input.Quantity), "Quantity", input.Quantity.ToString(CultureInfo.InvariantCulture), required: true, type: "number", step: "1", minimum: "1"),
                TextField(nameof(input.UnitCost), "Unit cost", input.UnitCost.ToString("0.00", CultureInfo.InvariantCulture), required: true, type: "number", step: "0.01", minimum: "0.01"),
                SelectField(nameof(input.Status), "Status", input.Status, new[] { "Pending", "Approved", "In transit", "Received" }.Select(value => new CrudOption(value, value)).ToList(), required: true),
                TextField(nameof(input.OrderDate), "Order date", input.OrderDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), required: true, type: "date"),
                TextField(nameof(input.ExpectedDate), "Expected date", input.ExpectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), required: true, type: "date")
            ],
            id);
    }

    private static PurchaseOrder ToEntity(PurchaseOrderInput input)
    {
        return new PurchaseOrder
        {
            OrderNumber = input.OrderNumber.Trim(),
            SupplierId = input.SupplierId,
            ProductId = input.ProductId,
            Quantity = input.Quantity,
            UnitCost = input.UnitCost,
            Status = input.Status,
            OrderDate = input.OrderDate.Date,
            ExpectedDate = input.ExpectedDate.Date
        };
    }

    private static PurchaseOrderInput ToInput(PurchaseOrder order)
    {
        return new PurchaseOrderInput
        {
            OrderNumber = order.OrderNumber,
            SupplierId = order.SupplierId,
            ProductId = order.ProductId,
            Quantity = order.Quantity,
            UnitCost = order.UnitCost,
            Status = order.Status,
            OrderDate = order.OrderDate,
            ExpectedDate = order.ExpectedDate
        };
    }
}
