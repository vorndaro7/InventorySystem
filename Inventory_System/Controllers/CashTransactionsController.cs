using System.Globalization;
using Inventory_System.Models;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Inventory_System.Controllers;

[Authorize(Policy = "AdminOnly")]
public class CashTransactionsController : CrudControllerBase
{
    private readonly ILogger<CashTransactionsController> _logger;

    public CashTransactionsController(ApplicationDbContext context, ILogger<CashTransactionsController> logger) : base(context)
    {
        _logger = logger;
    }

    [HttpGet]
    public Task<IActionResult> Create() => FormAsync(new CashTransactionInput(), null);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CashTransactionInput input)
    {
        if (!ModelState.IsValid)
        {
            return await FormAsync(input, null);
        }

        Context.CashTransactions.Add(ToEntity(input));
        try
        {
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not create cash transaction.");
            ModelState.AddModelError(string.Empty, "The cash transaction could not be saved. Please try again.");
            return await FormAsync(input, null);
        }
        TempData["Notice"] = "Cash transaction added.";
        return RedirectToAction("CashFlow", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var transaction = await Context.CashTransactions.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (transaction is null)
        {
            return NotFound();
        }

        return await FormAsync(ToInput(transaction), id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CashTransactionInput input)
    {
        var transaction = await Context.CashTransactions.FirstOrDefaultAsync(item => item.Id == id);
        if (transaction is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return await FormAsync(input, id);
        }

        transaction.Type = input.Type;
        transaction.Amount = input.Amount;
        transaction.Description = input.Description.Trim();
        transaction.Reference = Clean(input.Reference);
        transaction.TransactionDate = input.TransactionDate.Date;
        try
        {
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not update cash transaction {TransactionId}.", id);
            ModelState.AddModelError(string.Empty, "The cash transaction could not be saved. Please try again.");
            return await FormAsync(input, id);
        }
        TempData["Notice"] = "Cash transaction updated.";
        return RedirectToAction("CashFlow", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await Context.CashTransactions.FirstOrDefaultAsync(item => item.Id == id);
        if (transaction is null)
        {
            return NotFound();
        }

        Context.CashTransactions.Remove(transaction);
        try
        {
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not delete cash transaction {TransactionId}.", id);
            TempData["Error"] = "The cash transaction could not be deleted. Please try again.";
            return RedirectToAction("CashFlow", "Home");
        }
        TempData["Notice"] = "Cash transaction deleted.";
        return RedirectToAction("CashFlow", "Home");
    }

    private Task<IActionResult> FormAsync(CashTransactionInput input, int? id)
    {
        return RenderFormAsync(
            id.HasValue ? "Edit cash transaction" : "Add cash transaction",
            "Enter a real income or expense transaction. Amounts must be greater than zero.",
            "CashTransactions",
            id.HasValue ? nameof(Edit) : nameof(Create),
            "Home",
            "CashFlow",
            "CashFlow",
            [
                SelectField(nameof(input.Type), "Type", input.Type, new[] { "Income", "Expense" }.Select(value => new CrudOption(value, value)).ToList(), required: true),
                TextField(nameof(input.Amount), "Amount", input.Amount.ToString("0.00", CultureInfo.InvariantCulture), required: true, type: "number", step: "0.01", minimum: "0.01"),
                TextField(nameof(input.Description), "Description", input.Description, required: true),
                TextField(nameof(input.Reference), "Reference", input.Reference),
                TextField(nameof(input.TransactionDate), "Transaction date", input.TransactionDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), required: true, type: "date")
            ],
            id);
    }

    private static CashTransaction ToEntity(CashTransactionInput input)
    {
        return new CashTransaction
        {
            Type = input.Type,
            Amount = input.Amount,
            Description = input.Description.Trim(),
            Reference = Clean(input.Reference),
            TransactionDate = input.TransactionDate.Date
        };
    }

    private static CashTransactionInput ToInput(CashTransaction transaction)
    {
        return new CashTransactionInput
        {
            Type = transaction.Type,
            Amount = transaction.Amount,
            Description = transaction.Description,
            Reference = transaction.Reference,
            TransactionDate = transaction.TransactionDate
        };
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
