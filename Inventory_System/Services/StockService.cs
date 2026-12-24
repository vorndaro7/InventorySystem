using InventorySystem.Data;
using Inventory_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_System.Services;

public sealed class StockService : IStockService
{
    private readonly ApplicationDbContext _context;

    public StockService(ApplicationDbContext context) => _context = context;

    public async Task ApplyAsync(int productId, int quantity, string reason, string? userId, StockRule rule, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        var trimmedReason = ValidateReason(reason);

        var product = await _context.Products.FirstOrDefaultAsync(item => item.Id == productId, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");
        await ApplyAsync(product, quantity, trimmedReason, userId, rule, cancellationToken);
    }

    public async Task ApplyAsync(Product product, int quantity, string reason, string? userId, StockRule rule, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        var trimmedReason = ValidateReason(reason);

        rule.Apply(product, quantity);
        _context.StockTransactions.Add(new StockTransaction
        {
            Product = product,
            ProductId = product.Id,
            TransactionType = rule.TransactionType,
            Quantity = quantity,
            Notes = trimmedReason,
            UserId = userId,
            TransactionDate = DateTime.Now
        });
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static string ValidateReason(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("A reason is required.", nameof(reason));
        var trimmedReason = reason.Trim();
        if (trimmedReason.Length > 255) throw new ArgumentException("Reason must be 255 characters or fewer.", nameof(reason));
        return trimmedReason;
    }
}
