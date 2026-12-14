using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

public class SuppliersController : CrudControllerBase
{
    public SuppliersController(ApplicationDbContext context) : base(context)
    {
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
        await Context.SaveChangesAsync();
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
        await Context.SaveChangesAsync();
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

        if (await Context.PurchaseOrders.AnyAsync(order => order.SupplierId == id))
        {
            TempData["Notice"] = "This supplier has purchase orders and cannot be deleted.";
            return RedirectToAction("Suppliers", "Home");
        }

        Context.Suppliers.Remove(supplier);
        await Context.SaveChangesAsync();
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
