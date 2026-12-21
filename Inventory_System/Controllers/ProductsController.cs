using System.Globalization;
using System.Security.Claims;
using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Inventory_System.Services;

namespace Inventory_System.Controllers;

public class ProductsController : CrudControllerBase
{
    private readonly IStockService _stockService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ApplicationDbContext context, IStockService stockService, ILogger<ProductsController> logger) : base(context)
    {
        _stockService = stockService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return await FormAsync(new ProductInput(), null);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(ProductInput input)
    {
        await ValidateReferencesAndSkuAsync(input);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, null);
        }

        var product = new Product
        {
            Name = input.Name.Trim(),
            Sku = input.Sku.Trim(),
            Price = input.Price,
            LowStockThreshold = input.LowStockThreshold,
            CategoryId = input.CategoryId,
            SupplierId = input.SupplierId,
            Location = input.Location,
            Icon = input.Icon,
            CreatedAt = DateTime.Now
        };
        Context.Products.Add(product);
        try
        {
            if (input.Units > 0)
            {
                await _stockService.ApplyAsync(product, input.Units, "Opening stock", User.FindFirstValue(ClaimTypes.NameIdentifier), new StockIn());
            }
            else
            {
                await Context.SaveChangesAsync();
            }
        }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not create product {ProductSku}.", input.Sku); ModelState.AddModelError(string.Empty, "Could not save. This name or code may already exist."); return await FormAsync(input, null); }
        TempData["Notice"] = "Product added.";
        return Redirect("/Home/Index#inventory");
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await Context.Products.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        return await FormAsync(new ProductInput
        {
            Name = product.Name,
            Sku = product.Sku,
            Price = product.Price,
            LowStockThreshold = product.LowStockThreshold,
            CategoryId = product.CategoryId,
            SupplierId = product.SupplierId,
            Location = product.Location,
            Icon = product.Icon
        }, id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int id, ProductInput input)
    {
        var product = await Context.Products.FirstOrDefaultAsync(item => item.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        await ValidateReferencesAndSkuAsync(input, id);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, id);
        }

        product.Name = input.Name.Trim();
        product.Sku = input.Sku.Trim();
        product.Price = input.Price;
        product.LowStockThreshold = input.LowStockThreshold;
        product.CategoryId = input.CategoryId;
        product.SupplierId = input.SupplierId;
        product.Location = input.Location;
        product.Icon = input.Icon;
        product.UpdatedAt = DateTime.Now;
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException exception) { _logger.LogWarning(exception, "Product {ProductId} changed during the update.", id); ModelState.AddModelError(string.Empty, "This product's stock changed while you were editing. Reload the page and try again."); return await FormAsync(input, id); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not update product {ProductId}.", id); ModelState.AddModelError(string.Empty, "Could not save. This name or code may already exist."); return await FormAsync(input, id); }
        TempData["Notice"] = "Product updated.";
        return Redirect("/Home/Index#inventory");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await Context.Products.FirstOrDefaultAsync(item => item.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        var hasPurchaseOrders = await Context.PurchaseOrders.AnyAsync(order => order.ProductId == id);
        var hasShipments = await Context.Shipments.AnyAsync(shipment => shipment.ProductId == id);
        var hasStockHistory = await Context.StockTransactions.AnyAsync(transaction => transaction.ProductId == id);
        if (hasPurchaseOrders || hasShipments || hasStockHistory)
        {
            TempData["Notice"] = "This product has related records or stock history and cannot be deleted.";
            return Redirect("/Home/Index#inventory");
        }

        Context.Products.Remove(product);
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not delete product {ProductId}.", id); TempData["Notice"] = "Could not delete this product because it is still in use."; return Redirect("/Home/Index#inventory"); }
        TempData["Notice"] = "Product deleted.";
        return Redirect("/Home/Index#inventory");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StockIn(int id, int quantity, string reason)
    {
        try
        {
            await _stockService.ApplyAsync(id, quantity, reason, User.FindFirstValue(ClaimTypes.NameIdentifier), new StockIn());
            TempData["Notice"] = "Stock received.";
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or KeyNotFoundException or DbUpdateException)
        {
            TempData["Error"] = exception is InvalidOperationException ? "The stock movement would make inventory invalid." : "The stock movement could not be saved.";
        }
        return Redirect("/Home/Index#inventory");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StockOut(int id, int quantity, string reason)
    {
        try
        {
            await _stockService.ApplyAsync(id, quantity, reason, User.FindFirstValue(ClaimTypes.NameIdentifier), new StockOut());
            TempData["Notice"] = "Stock issued.";
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or KeyNotFoundException or DbUpdateException)
        {
            TempData["Error"] = exception is InvalidOperationException ? "There is not enough stock for this movement." : "The stock movement could not be saved.";
        }
        return Redirect("/Home/Index#inventory");
    }

    private async Task ValidateReferencesAndSkuAsync(ProductInput input, int? currentId = null)
    {
        input.Name = (input.Name ?? string.Empty).Trim();
        input.Sku = (input.Sku ?? string.Empty).Trim();

        if (await Context.Products.AnyAsync(product => product.Id != currentId && product.Sku == input.Sku))
        {
            ModelState.AddModelError(nameof(input.Sku), "A product with this SKU already exists.");
        }

        if (input.CategoryId.HasValue &&
            !await Context.Categories.AnyAsync(category => category.Id == input.CategoryId.Value))
        {
            ModelState.AddModelError(nameof(input.CategoryId), "Select a valid category.");
        }

        if (input.SupplierId.HasValue && !await Context.Suppliers.AnyAsync(supplier => supplier.Id == input.SupplierId.Value))
        {
            ModelState.AddModelError(nameof(input.SupplierId), "Select a valid supplier.");
        }

        if (!await Context.Warehouses.AnyAsync(warehouse => warehouse.Name == input.Location))
        {
            ModelState.AddModelError(nameof(input.Location), "Select a valid warehouse.");
        }
    }

    private async Task<IActionResult> FormAsync(ProductInput input, int? id)
    {
        var categories = await Context.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync();
        var suppliers = await Context.Suppliers.AsNoTracking().OrderBy(supplier => supplier.Name).ToListAsync();
        var warehouses = await Context.Warehouses.AsNoTracking().OrderBy(warehouse => warehouse.Name).ToListAsync();
        var categoryOptions = new List<CrudOption> { new("", "No category") };
        categoryOptions.AddRange(categories.Select(category => new CrudOption(
            category.Id.ToString(CultureInfo.InvariantCulture),
            category.Name)));

        var iconOptions = new List<CrudOption>
        {
            new("headphones", "Headphones"),
            new("dress", "Dress"),
            new("bag", "Bag"),
            new("speaker", "Speaker"),
            new("shirt", "Shirt"),
            new("food", "Food")
        };

        return await RenderFormAsync(
            id.HasValue ? "Edit product" : "Add product",
            "Update product information and stock details.",
            "Products",
            id.HasValue ? nameof(Edit) : nameof(Create),
            "Home",
            "Index",
            "Inventory",
            [
                TextField(nameof(input.Name), "Product name", input.Name, required: true),
                TextField(nameof(input.Sku), "SKU", input.Sku, required: true),
                TextField(nameof(input.Price), "Unit price", input.Price.ToString("0.00", CultureInfo.InvariantCulture), required: true, type: "number", step: "0.01", minimum: "0"),
                TextField(nameof(input.LowStockThreshold), "Low-stock threshold", input.LowStockThreshold.ToString(CultureInfo.InvariantCulture), required: true, type: "number", step: "1", minimum: "0"),
                SelectField(nameof(input.CategoryId), "Category", input.CategoryId?.ToString(CultureInfo.InvariantCulture), categoryOptions),
                SelectField(nameof(input.SupplierId), "Supplier", input.SupplierId?.ToString(CultureInfo.InvariantCulture), new List<CrudOption> { new("", "No supplier") }.Concat(suppliers.Select(supplier => new CrudOption(supplier.Id.ToString(CultureInfo.InvariantCulture), supplier.Name))).ToList()),
                SelectField(nameof(input.Location), "Warehouse", input.Location, warehouses.Select(warehouse => new CrudOption(warehouse.Name, warehouse.Name)).ToList(), required: true),
                SelectField(nameof(input.Icon), "Product icon", input.Icon, iconOptions, required: true)
            ],
            id);
    }
}
