using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Inventory_System.Controllers;

[Authorize(Policy = "AdminOnly")]
public class WarehousesController : CrudControllerBase
{
    private readonly ILogger<WarehousesController> _logger;

    public WarehousesController(ApplicationDbContext context, ILogger<WarehousesController> logger) : base(context)
    {
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return await FormAsync(new WarehouseInput(), null);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WarehouseInput input)
    {
        input.Name = input.Name?.Trim() ?? string.Empty;
        if (await Context.Warehouses.AnyAsync(warehouse => warehouse.Name == input.Name))
        {
            ModelState.AddModelError(nameof(input.Name), "A warehouse with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            return await FormAsync(input, null);
        }

        Context.Warehouses.Add(new Warehouse
        {
            Name = input.Name,
            Address = Clean(input.Address),
            CreatedAt = DateTime.Now
        });
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not create warehouse {WarehouseName}.", input.Name); ModelState.AddModelError(string.Empty, "Could not save. This name may already exist."); return await FormAsync(input, null); }
        TempData["Notice"] = "Warehouse added.";
        return RedirectToAction("Warehouses", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var warehouse = await Context.Warehouses.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (warehouse is null)
        {
            return NotFound();
        }

        return await FormAsync(new WarehouseInput { Name = warehouse.Name, Address = warehouse.Address }, id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WarehouseInput input)
    {
        var warehouse = await Context.Warehouses.FirstOrDefaultAsync(item => item.Id == id);
        if (warehouse is null)
        {
            return NotFound();
        }

        input.Name = input.Name?.Trim() ?? string.Empty;
        if (await Context.Warehouses.AnyAsync(item => item.Id != id && item.Name == input.Name))
        {
            ModelState.AddModelError(nameof(input.Name), "A warehouse with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            return await FormAsync(input, id);
        }

        var previousName = warehouse.Name;
        warehouse.Name = input.Name;
        warehouse.Address = Clean(input.Address);
        var products = await Context.Products.Where(product => product.Location == previousName).ToListAsync();
        foreach (var product in products)
        {
            product.Location = warehouse.Name;
        }

        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not update warehouse {WarehouseId}.", id); ModelState.AddModelError(string.Empty, "Could not save. This name may already exist."); return await FormAsync(input, id); }
        TempData["Notice"] = "Warehouse updated.";
        return RedirectToAction("Warehouses", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var warehouse = await Context.Warehouses.FirstOrDefaultAsync(item => item.Id == id);
        if (warehouse is null)
        {
            return NotFound();
        }

        if (await Context.Products.AnyAsync(product => product.Location == warehouse.Name))
        {
            TempData["Notice"] = "Move this warehouse's products to another location before deleting it.";
            return RedirectToAction("Warehouses", "Home");
        }

        Context.Warehouses.Remove(warehouse);
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not delete warehouse {WarehouseId}.", id); TempData["Notice"] = "Could not delete this warehouse because it is still in use."; return RedirectToAction("Warehouses", "Home"); }
        TempData["Notice"] = "Warehouse deleted.";
        return RedirectToAction("Warehouses", "Home");
    }

    private Task<IActionResult> FormAsync(WarehouseInput input, int? id)
    {
        var postAction = id.HasValue ? nameof(Edit) : nameof(Create);
        return RenderFormAsync(
            id.HasValue ? "Edit warehouse" : "Add warehouse",
            "Warehouse locations are used by inventory products.",
            "Warehouses",
            postAction,
            "Home",
            "Warehouses",
            "Warehouses",
            [
                TextField(nameof(input.Name), "Warehouse name", input.Name, required: true),
                TextField(nameof(input.Address), "Address", input.Address)
            ],
            id);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
