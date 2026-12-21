using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Inventory_System.Controllers;

[Authorize(Policy = "AdminOnly")]
public class SuppliersController : CrudControllerBase
{
    private readonly ILogger<SuppliersController> _logger;

    public SuppliersController(ApplicationDbContext context, ILogger<SuppliersController> logger) : base(context)
    {
        _logger = logger;
    }

    [HttpGet]
    public Task<IActionResult> Create() => FormAsync(new SupplierInput(), null);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierInput input)
    {
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, null);
        }

        Context.Suppliers.Add(new Supplier
        {
            Name = input.Name.Trim(),
            ContactEmail = Clean(input.ContactEmail),
            Phone = Clean(input.Phone),
            Address = Clean(input.Address),
            CreatedAt = DateTime.Now
        });
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not create supplier {SupplierName}.", input.Name); ModelState.AddModelError(string.Empty, "Could not save. This name or code may already exist."); return await FormAsync(input, null); }
        TempData["Notice"] = "Supplier added.";
        return RedirectToAction("Suppliers", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var supplier = await Context.Suppliers.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (supplier is null)
        {
            return NotFound();
        }

        return await FormAsync(new SupplierInput
        {
            Name = supplier.Name,
            ContactEmail = supplier.ContactEmail,
            Phone = supplier.Phone,
            Address = supplier.Address
        }, id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierInput input)
    {
        var supplier = await Context.Suppliers.FirstOrDefaultAsync(item => item.Id == id);
        if (supplier is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return await FormAsync(input, id);
        }

        supplier.Name = input.Name.Trim();
        supplier.ContactEmail = Clean(input.ContactEmail);
        supplier.Phone = Clean(input.Phone);
        supplier.Address = Clean(input.Address);
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not update supplier {SupplierId}.", id); ModelState.AddModelError(string.Empty, "Could not save. This name or code may already exist."); return await FormAsync(input, id); }
        TempData["Notice"] = "Supplier updated.";
        return RedirectToAction("Suppliers", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var supplier = await Context.Suppliers.FirstOrDefaultAsync(item => item.Id == id);
        if (supplier is null)
        {
            return NotFound();
        }

        var productCount = await Context.Products.CountAsync(product => product.SupplierId == id);
        if (productCount > 0)
        {
            TempData["Notice"] = $"This supplier is used by {productCount} product(s) and cannot be deleted.";
            return RedirectToAction("Suppliers", "Home");
        }

        if (await Context.PurchaseOrders.AnyAsync(order => order.SupplierId == id))
        {
            TempData["Notice"] = "This supplier has purchase orders and cannot be deleted.";
            return RedirectToAction("Suppliers", "Home");
        }

        Context.Suppliers.Remove(supplier);
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not delete supplier {SupplierId}.", id); TempData["Notice"] = "Could not delete this supplier because it is still in use."; return RedirectToAction("Suppliers", "Home"); }
        TempData["Notice"] = "Supplier deleted.";
        return RedirectToAction("Suppliers", "Home");
    }

    private Task<IActionResult> FormAsync(SupplierInput input, int? id)
    {
        return RenderFormAsync(
            id.HasValue ? "Edit supplier" : "Add supplier",
            "Supplier contact information used by purchase orders.",
            "Suppliers",
            id.HasValue ? nameof(Edit) : nameof(Create),
            "Home",
            "Suppliers",
            "Suppliers",
            [
                TextField(nameof(input.Name), "Supplier name", input.Name, required: true),
                TextField(nameof(input.ContactEmail), "Email", input.ContactEmail, type: "email"),
                TextField(nameof(input.Phone), "Phone", input.Phone),
                TextField(nameof(input.Address), "Address", input.Address)
            ],
            id);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
