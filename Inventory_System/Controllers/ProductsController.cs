using System.Globalization;
using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

public class ProductsController : CrudControllerBase
{
    public ProductsController(ApplicationDbContext context) : base(context)
    {
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return await FormAsync(new ProductInput(), null);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductInput input)
    {
        await ValidateReferencesAndSkuAsync(input);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, null);
        }

        Context.Products.Add(new Product
        {
            Name = input.Name.Trim(),
            Sku = input.Sku.Trim(),
            Price = input.Price,
            Units = input.Units,
            LowStockThreshold = input.LowStockThreshold,
            CategoryId = input.CategoryId,
            Location = input.Location,
            Icon = input.Icon,
            CreatedAt = DateTime.Now
        });
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Product added.";
        return Redirect("/Home/Index#inventory");
    }

    [HttpGet]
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
            Units = product.Units,
            LowStockThreshold = product.LowStockThreshold,
            CategoryId = product.CategoryId,
            Location = product.Location,
            Icon = product.Icon
        }, id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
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
        product.Units = input.Units;
        product.LowStockThreshold = input.LowStockThreshold;
        product.CategoryId = input.CategoryId;
        product.Location = input.Location;
        product.Icon = input.Icon;
        product.UpdatedAt = DateTime.Now;
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Product updated.";
        return Redirect("/Home/Index#inventory");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await Context.Products.FirstOrDefaultAsync(item => item.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        var hasPurchaseOrders = await Context.PurchaseOrders.AnyAsync(order => order.ProductId == id);
        var hasShipments = await Context.Shipments.AnyAsync(shipment => shipment.ProductId == id);
        if (hasPurchaseOrders || hasShipments)
        {
            TempData["Notice"] = "This product has purchase orders or shipments and cannot be deleted.";
            return Redirect("/Home/Index#inventory");
        }

        Context.Products.Remove(product);
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Product deleted.";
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

        if (!await Context.Warehouses.AnyAsync(warehouse => warehouse.Name == input.Location))
        {
            ModelState.AddModelError(nameof(input.Location), "Select a valid warehouse.");
        }
    }

    private async Task<IActionResult> FormAsync(ProductInput input, int? id)
    {
        var categories = await Context.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync();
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
                TextField(nameof(input.Units), "Units in stock", input.Units.ToString(CultureInfo.InvariantCulture), required: true, type: "number", step: "1", minimum: "0"),
                TextField(nameof(input.LowStockThreshold), "Low-stock threshold", input.LowStockThreshold.ToString(CultureInfo.InvariantCulture), required: true, type: "number", step: "1", minimum: "0"),
                SelectField(nameof(input.CategoryId), "Category", input.CategoryId?.ToString(CultureInfo.InvariantCulture), categoryOptions),
                SelectField(nameof(input.Location), "Warehouse", input.Location, warehouses.Select(warehouse => new CrudOption(warehouse.Name, warehouse.Name)).ToList(), required: true),
                SelectField(nameof(input.Icon), "Product icon", input.Icon, iconOptions, required: true)
            ],
            id);
    }
}
