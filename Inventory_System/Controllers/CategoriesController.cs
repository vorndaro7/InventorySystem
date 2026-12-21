using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

[Authorize(Policy = "AdminOnly")]
public sealed class CategoriesController : CrudControllerBase
{
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(ApplicationDbContext context, ILogger<CategoriesController> logger) : base(context) => _logger = logger;

    [HttpGet] public Task<IActionResult> Create() => FormAsync(new CategoryInput(), null);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryInput input)
    {
        input.Name = (input.Name ?? string.Empty).Trim();
        if (await Context.Categories.AnyAsync(category => category.Name == input.Name)) ModelState.AddModelError(nameof(input.Name), "A category with this name already exists.");
        if (!ModelState.IsValid) return await FormAsync(input, null);
        Context.Categories.Add(new Category { Name = input.Name, Description = Clean(input.Description), CreatedAt = DateTime.Now });
        try { await Context.SaveChangesAsync(); TempData["Notice"] = "Category added."; }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not create category {CategoryName}.", input.Name); ModelState.AddModelError(string.Empty, "Could not save. This name may already exist."); return await FormAsync(input, null); }
        return RedirectToAction("Categories", "Home");
    }

    [HttpGet] public async Task<IActionResult> Edit(int id)
    {
        var category = await Context.Categories.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return category is null ? NotFound() : await FormAsync(new CategoryInput { Name = category.Name, Description = category.Description }, id);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryInput input)
    {
        var category = await Context.Categories.FirstOrDefaultAsync(item => item.Id == id);
        if (category is null) return NotFound();
        input.Name = (input.Name ?? string.Empty).Trim();
        if (await Context.Categories.AnyAsync(item => item.Id != id && item.Name == input.Name)) ModelState.AddModelError(nameof(input.Name), "A category with this name already exists.");
        if (!ModelState.IsValid) return await FormAsync(input, id);
        category.Name = input.Name; category.Description = Clean(input.Description);
        try { await Context.SaveChangesAsync(); TempData["Notice"] = "Category updated."; }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not update category {CategoryId}.", id); ModelState.AddModelError(string.Empty, "Could not save. This name may already exist."); return await FormAsync(input, id); }
        return RedirectToAction("Categories", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await Context.Categories.FirstOrDefaultAsync(item => item.Id == id);
        if (category is null) return NotFound();
        if (await Context.Products.AnyAsync(product => product.CategoryId == id)) { TempData["Notice"] = "This category is still used by products."; return RedirectToAction("Categories", "Home"); }
        Context.Categories.Remove(category);
        try { await Context.SaveChangesAsync(); TempData["Notice"] = "Category deleted."; }
        catch (DbUpdateException exception) { _logger.LogError(exception, "Could not delete category {CategoryId}.", id); TempData["Error"] = "The category could not be deleted because it is still in use."; }
        return RedirectToAction("Categories", "Home");
    }

    private Task<IActionResult> FormAsync(CategoryInput input, int? id) => RenderFormAsync(id.HasValue ? "Edit category" : "Add category", "Manage product categories.", "Categories", id.HasValue ? nameof(Edit) : nameof(Create), "Home", "Categories", "Categories", [TextField(nameof(input.Name), "Category name", input.Name, required: true), TextField(nameof(input.Description), "Description", input.Description)], id);
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
