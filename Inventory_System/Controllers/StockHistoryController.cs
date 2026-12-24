using System.Security.Claims;
using Inventory_System.Models;
using Inventory_System.Services;
using InventorySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Controllers;

[Authorize(Policy = "StaffOrAdmin")]
public sealed class StockHistoryController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IStockService _stockService;

    public StockHistoryController(ApplicationDbContext context, IStockService stockService)
    {
        _context = context;
        _stockService = stockService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? productId, string? type, DateTime? from, DateTime? to, int page = 1)
    {
        const int pageSize = 20;
        page = Math.Max(1, page);
        var query = _context.StockTransactions.AsNoTracking().Include(item => item.Product).AsQueryable();
        if (productId.HasValue) query = query.Where(item => item.ProductId == productId.Value);
        if (type is "IN" or "OUT") query = query.Where(item => item.TransactionType == type);
        if (from.HasValue) query = query.Where(item => item.TransactionDate >= from.Value.Date);
        if (to.HasValue) query = query.Where(item => item.TransactionDate < to.Value.Date.AddDays(1));
        var total = await query.CountAsync();
        var pageCount = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, pageCount);
        var transactions = await query.OrderByDescending(item => item.TransactionDate)
            .ThenByDescending(item => item.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        var userIds = transactions.Select(item => item.UserId)
            .Where(userId => userId is not null)
            .Distinct()
            .ToList();
        var userEmails = userIds.Count == 0
            ? new Dictionary<string, string?>()
            : await _context.Users.AsNoTracking()
                .Where(user => userIds.Contains(user.Id))
                .ToDictionaryAsync(user => user.Id, user => user.Email);
        ViewData["ActiveNav"] = "StockHistory";
        ViewData["ProductCount"] = await _context.Products.CountAsync();
        return View(new StockHistoryViewModel
        {
            Transactions = transactions,
            Products = await _context.Products.AsNoTracking().OrderBy(item => item.Name).ToListAsync(),
            UserEmails = userEmails,
            ProductId = productId, Type = type, From = from, To = to, Page = page, PageCount = pageCount, PageSize = pageSize
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adjust(int productId, string type, int quantity, string? reason)
    {
        if ((reason?.Trim().Length ?? 0) > 255)
        {
            TempData["Error"] = "Reason must be 255 characters or fewer.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            StockRule? rule = type == "IN" ? new StockIn() : type == "OUT" ? new StockOut() : null;
            if (rule is null) throw new ArgumentException("Choose IN or OUT.");
            await _stockService.ApplyAsync(productId, quantity, reason ?? string.Empty, User.FindFirstValue(ClaimTypes.NameIdentifier), rule);
            TempData["Notice"] = "Stock adjustment saved.";
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or KeyNotFoundException or DbUpdateException)
        {
            TempData["Error"] = exception is InvalidOperationException ? "The adjustment would make stock negative." : "The stock adjustment could not be saved.";
        }
        return RedirectToAction(nameof(Index));
    }
}
