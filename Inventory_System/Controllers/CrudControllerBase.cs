using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

public abstract class CrudControllerBase : Controller
{
    protected CrudControllerBase(ApplicationDbContext context)
    {
        Context = context;
    }

    protected ApplicationDbContext Context { get; }

    protected async Task<IActionResult> RenderFormAsync(
        string title,
        string description,
        string controller,
        string postAction,
        string backController,
        string backAction,
        string activeNav,
        List<CrudField> fields,
        int? routeId = null)
    {
        ViewData["Title"] = title;
        ViewData["ActiveNav"] = activeNav;
        ViewData["ProductCount"] = await Context.Products.CountAsync();

        return View("~/Views/Shared/CrudForm.cshtml", new CrudFormViewModel
        {
            Title = title,
            Description = description,
            Controller = controller,
            PostAction = postAction,
            BackController = backController,
            BackAction = backAction,
            RouteId = routeId,
            Fields = fields
        });
    }

    protected static CrudField TextField(
        string name,
        string label,
        string? value,
        bool required = false,
        string type = "text",
        string? step = null,
        string? minimum = null,
        bool readOnly = false)
    {
        return new CrudField
        {
            Name = name,
            Label = label,
            Value = value,
            Required = required,
            Type = type,
            Step = step,
            Minimum = minimum,
            ReadOnly = readOnly
        };
    }

    protected static CrudField SelectField(
        string name,
        string label,
        string? value,
        List<CrudOption> options,
        bool required = false,
        bool readOnly = false)
    {
        return new CrudField
        {
            Name = name,
            Label = label,
            Value = value,
            Required = required,
            ReadOnly = readOnly,
            Options = options
        };
    }
}
