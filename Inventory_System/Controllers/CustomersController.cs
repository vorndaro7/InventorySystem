using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

public class CustomersController : CrudControllerBase
{
    public CustomersController(ApplicationDbContext context) : base(context)
    {
    }

    [HttpGet]
    public Task<IActionResult> Create() => FormAsync(new CustomerInput(), null);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerInput input)
    {
        input.Email = (input.Email ?? string.Empty).Trim();
        await ValidateEmailAsync(input.Email);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, null);
        }

        Context.Customers.Add(new Customer
        {
            Name = input.Name.Trim(),
            Email = input.Email,
            Phone = Clean(input.Phone),
            Address = Clean(input.Address),
            CreatedAt = DateTime.Now
        });
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Customer added.";
        return RedirectToAction("Customers", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var customer = await Context.Customers.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (customer is null)
        {
            return NotFound();
        }

        return await FormAsync(new CustomerInput
        {
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address
        }, id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CustomerInput input)
    {
        var customer = await Context.Customers.FirstOrDefaultAsync(item => item.Id == id);
        if (customer is null)
        {
            return NotFound();
        }

        input.Email = (input.Email ?? string.Empty).Trim();
        await ValidateEmailAsync(input.Email, id);
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, id);
        }

        customer.Name = input.Name.Trim();
        customer.Email = input.Email;
        customer.Phone = Clean(input.Phone);
        customer.Address = Clean(input.Address);
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Customer updated.";
        return RedirectToAction("Customers", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await Context.Customers.FirstOrDefaultAsync(item => item.Id == id);
        if (customer is null)
        {
            return NotFound();
        }

        Context.Customers.Remove(customer);
        await Context.SaveChangesAsync();
        TempData["Notice"] = "Customer deleted.";
        return RedirectToAction("Customers", "Home");
    }

    private async Task ValidateEmailAsync(string email, int? currentId = null)
    {
        if (await Context.Customers.AnyAsync(customer => customer.Id != currentId && customer.Email == email))
        {
            ModelState.AddModelError(nameof(CustomerInput.Email), "A customer with this email already exists.");
        }
    }

    private Task<IActionResult> FormAsync(CustomerInput input, int? id)
    {
        return RenderFormAsync(
            id.HasValue ? "Edit customer" : "Add customer",
            "Customer contact information.",
            "Customers",
            id.HasValue ? nameof(Edit) : nameof(Create),
            "Home",
            "Customers",
            "Customers",
            [
                TextField(nameof(input.Name), "Customer name", input.Name, required: true),
                TextField(nameof(input.Email), "Email", input.Email, required: true, type: "email"),
                TextField(nameof(input.Phone), "Phone", input.Phone),
                TextField(nameof(input.Address), "Address", input.Address)
            ],
            id);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
