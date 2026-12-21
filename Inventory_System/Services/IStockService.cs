using Inventory_System.Models;

namespace Inventory_System.Services;

public interface IStockService
{
    Task ApplyAsync(int productId, int quantity, string reason, string? userId, StockRule rule, CancellationToken cancellationToken = default);
    Task ApplyAsync(Product product, int quantity, string reason, string? userId, StockRule rule, CancellationToken cancellationToken = default);
}
