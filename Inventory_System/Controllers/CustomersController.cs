using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Inventory_System.Controllers;

[Authorize(Policy = "AdminOnly")]
public class CustomersController : CrudControllerBase
{
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(ApplicationDbContext context, ILogger<CustomersController> logger) : base(context)
    {
        _logger = logger;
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
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not create customer {CustomerEmail}.", input.Email); ModelState.AddModelError(string.Empty, "Could not save. This email may already exist."); return await FormAsync(input, null); }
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
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not update customer {CustomerId}.", id); ModelState.AddModelError(string.Empty, "Could not save. This email may already exist."); return await FormAsync(input, id); }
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
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not delete customer {CustomerId}.", id); TempData["Notice"] = "Could not delete this customer because it is still in use."; return RedirectToAction("Customers", "Home"); }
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
