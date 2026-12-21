using Inventory_System.Models;

namespace Inventory_System.Services;

public abstract class StockRule
{
    public abstract string TransactionType { get; }

    public abstract void Apply(Product product, int quantity);
}

public sealed class StockIn : StockRule
{
    public override string TransactionType => "IN";

    public override void Apply(Product product, int quantity) => product.Apply(quantity);
}

public sealed class StockOut : StockRule
{
    public override string TransactionType => "OUT";

    public override void Apply(Product product, int quantity) => product.Apply(-quantity);
}
