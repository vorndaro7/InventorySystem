using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_System.Models;
using InventorySystem.Data;
using Inventory_System.Services;

namespace Inventory_System.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;
    private readonly HeaderUserFactory _headerUserFactory;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, HeaderUserFactory headerUserFactory)
    {
        _logger = logger;
        _context = context;
        _headerUserFactory = headerUserFactory;
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> Index()
    {
        var products = await _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .OrderBy(product => product.Id)
            .ToListAsync();
        var cashTotals = await _context.CashTransactions
            .AsNoTracking()
            .GroupBy(transaction => transaction.Type)
            .Select(group => new { Type = group.Key, Total = group.Sum(transaction => transaction.Amount) })
            .ToDictionaryAsync(group => group.Type, group => group.Total);

        var totalProducts = products.Count;
        var inStockProducts = products.Count(product => product.Units > product.LowStockThreshold);
        var lowStockRule = Product.LowStockAlertRule.Compile();
        var lowStockProducts = products.Count(product => product.Units > 0 && lowStockRule(product));
        var outOfStockProducts = products.Count(product => product.Units == 0);
        var inStockPercent = totalProducts == 0 ? 0 : (int)Math.Round(inStockProducts * 100d / totalProducts);
        var lowStockPercent = totalProducts == 0 ? 0 : (int)Math.Round(lowStockProducts * 100d / totalProducts);
        var outOfStockPercent = totalProducts == 0 ? 0 : (int)Math.Round(outOfStockProducts * 100d / totalProducts);

        ViewData["ActiveNav"] = "Dashboard";
        ViewData["ProductCount"] = products.Count;
        var cashIncome = cashTotals.GetValueOrDefault("Income");
        var cashExpenses = cashTotals.GetValueOrDefault("Expense");
        ViewData["CashIncome"] = cashIncome.ToString("C");
        ViewData["CashExpenses"] = cashExpenses.ToString("C");
        ViewData["CashNet"] = cashTotals.Sum(transaction => transaction.Key == "Income" ? transaction.Value : -transaction.Value).ToString("C");
        var lowStockAlerts = products.Where(lowStockRule).OrderBy(product => product.Units).ThenBy(product => product.Name).Take(5).ToList();
        var headerUser = await _headerUserFactory.CreateAsync(User) ?? new HeaderUserViewModel();
        return View(new DashboardViewModel
        {
            Products = products,
            TotalProducts = totalProducts,
            InStockProducts = inStockProducts,
            LowStockProducts = lowStockProducts,
            OutOfStockProducts = outOfStockProducts,
            InStockPercent = inStockPercent,
            LowStockPercent = lowStockPercent,
            OutOfStockPercent = outOfStockPercent,
            LowStockAlerts = lowStockAlerts,
            MoreLowStockAlerts = Math.Max(0, headerUser.AlertCount - lowStockAlerts.Count),
            HeaderUser = headerUser
        });
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> Warehouses()
    {
        var products = await _context.Products.AsNoTracking().ToListAsync();
        var warehouses = await _context.Warehouses
            .AsNoTracking()
            .OrderBy(warehouse => warehouse.Name)
            .ToListAsync();
        var productsByWarehouse = products
            .GroupBy(product => product.Location)
            .ToDictionary(group => group.Key, group => group.ToList());

        return await RenderWorkspaceAsync(new WorkspacePageViewModel
        {
            Title = "Warehouses",
            Description = "Stock totals and availability grouped by product location.",
            Columns = ["Warehouse", "Products", "Units", "Low stock", "Out of stock"],
            ResourceController = "Warehouses",
            Rows = warehouses.Select(warehouse =>
            {
                productsByWarehouse.TryGetValue(warehouse.Name, out var assignedProducts);
                assignedProducts ??= [];
                return new WorkspaceRow(warehouse.Id,
                [
                    warehouse.Name,
                    assignedProducts.Count.ToString("N0"),
                    assignedProducts.Sum(product => product.Units).ToString("N0"),
                    assignedProducts.Count(product => product.Units > 0 && product.Units <= product.LowStockThreshold).ToString("N0"),
                    assignedProducts.Count(product => product.Units == 0).ToString("N0")
                ]);
            }).ToList(),
            EmptyMessage = "No warehouse locations are assigned to products yet.",
            Metrics =
            [
                new WorkspaceMetric("Warehouses", warehouses.Count.ToString("N0"), "Product locations"),
                new WorkspaceMetric("Products", products.Count.ToString("N0"), "Across all locations"),
                new WorkspaceMetric("Units on hand", products.Sum(product => product.Units).ToString("N0"), "Total inventory")
            ]
        }, "Warehouses");
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> Suppliers()
    {
        var suppliers = await _context.Suppliers
            .AsNoTracking()
            .OrderBy(supplier => supplier.Name)
            .ToListAsync();

        return await RenderWorkspaceAsync(new WorkspacePageViewModel
        {
            Title = "Suppliers",
            Description = "Supplier contact information currently stored in the database.",
            Columns = ["Supplier", "Email", "Phone", "Address"],
            ResourceController = "Suppliers",
            Rows = suppliers.Select(supplier => new WorkspaceRow(supplier.Id, new[]
            {
                supplier.Name,
                supplier.ContactEmail ?? "—",
                supplier.Phone ?? "—",
                supplier.Address ?? "—"
            })).ToList(),
            EmptyMessage = "No suppliers have been added to the database yet.",
            Metrics =
            [
                new WorkspaceMetric("Suppliers", suppliers.Count.ToString("N0"), "Saved records")
            ]
        }, "Suppliers");
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> Categories()
    {
        var categories = await _context.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync();
        return await RenderWorkspaceAsync(new WorkspacePageViewModel { Title = "Categories", Description = "Product categories stored in the database.", Columns = ["Category", "Description", "Created"], ResourceController = "Categories", Rows = categories.Select(category => new WorkspaceRow(category.Id, [category.Name, category.Description ?? "—", category.CreatedAt.ToString("d")])).ToList(), EmptyMessage = "No categories have been added yet." }, "Categories");
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> PurchaseOrders()
    {
        var orders = await _context.PurchaseOrders
            .AsNoTracking()
            .Include(order => order.Supplier)
            .Include(order => order.Product)
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync();

        return await RenderWorkspaceAsync(new WorkspacePageViewModel
        {
            Title = "Purchase orders",
            TableTitle = "Recent purchase orders",
            Description = "Purchase orders saved for suppliers and products.",
            Columns = ["Order", "Supplier", "Product", "Quantity", "Total", "Status", "Expected"],
            ResourceController = "PurchaseOrders",
            Rows = orders.Select(order => new WorkspaceRow(order.Id, new[]
            {
                order.OrderNumber,
                order.Supplier.Name,
                order.Product.Name,
                order.Quantity.ToString("N0"),
                (order.Quantity * order.UnitCost).ToString("C"),
                order.Status,
                order.ExpectedDate.ToString("d")
            })).ToList(),
            EmptyMessage = "No purchase orders have been added yet.",
            Metrics =
            [
                new WorkspaceMetric("Purchase orders", orders.Count.ToString("N0"), "Saved records"),
                new WorkspaceMetric("Open orders", orders.Count(order => order.Status != "Received").ToString("N0"), "Not yet received"),
                new WorkspaceMetric("Order value", orders.Sum(order => order.Quantity * order.UnitCost).ToString("C"), "All listed orders")
            ]
        }, "PurchaseOrders");
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> Shipments()
    {
        var shipments = await _context.Shipments
            .AsNoTracking()
            .Include(shipment => shipment.Product)
            .OrderByDescending(shipment => shipment.ShippedAt)
            .ToListAsync();

        return await RenderWorkspaceAsync(new WorkspacePageViewModel
        {
            Title = "Shipments",
            TableTitle = "Recent shipments",
            Description = "Shipment status and delivery information from saved records.",
            Columns = ["Shipment", "Product", "Quantity", "Destination", "Status", "Shipped", "Expected"],
            ResourceController = "Shipments",
            Rows = shipments.Select(shipment => new WorkspaceRow(shipment.Id, new[]
            {
                shipment.ShipmentNumber,
                shipment.Product.Name,
                shipment.Quantity.ToString("N0"),
                shipment.Destination,
                shipment.Status + (shipment.Status != "Delivered" && shipment.ExpectedDelivery.Date < DateTime.Today ? " (Overdue)" : string.Empty),
                shipment.ShippedAt.ToString("d"),
                shipment.ExpectedDelivery.ToString("d")
            })).ToList(),
            EmptyMessage = "No shipments have been added yet.",
            Metrics =
            [
                new WorkspaceMetric("Shipments", shipments.Count.ToString("N0"), "Saved records"),
                new WorkspaceMetric("In transit", shipments.Count(shipment => shipment.Status == "In transit").ToString("N0"), "Currently moving"),
                new WorkspaceMetric("Preparing", shipments.Count(shipment => shipment.Status == "Preparing").ToString("N0"), "Awaiting dispatch")
            ]
        }, "Shipments");
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> Reports()
    {
        var products = await _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .ToListAsync();
        var categories = products
            .GroupBy(product => product.Category?.Name ?? "Uncategorized")
            .OrderBy(group => group.Key)
            .ToList();

        return await RenderWorkspaceAsync(new WorkspacePageViewModel
        {
            Title = "Reports",
            Description = "Inventory summary calculated from the products currently in the database.",
            Columns = ["Category", "Products", "Units", "Inventory value"],
            Rows = categories.Select(group => new WorkspaceRow(null, new[]
            {
                group.Key,
                group.Count().ToString("N0"),
                group.Sum(product => product.Units).ToString("N0"),
                group.Sum(product => product.Units * product.Price).ToString("C")
            })).ToList(),
            EmptyMessage = "Add products to generate inventory reports.",
            Metrics =
            [
                new WorkspaceMetric("Products", products.Count.ToString("N0"), "Inventory records"),
                new WorkspaceMetric("Units", products.Sum(product => product.Units).ToString("N0"), "Units on hand"),
                new WorkspaceMetric("Low stock", products.Count(product => product.Units > 0 && product.Units <= product.LowStockThreshold).ToString("N0"), "Needs review"),
                new WorkspaceMetric("Inventory value", products.Sum(product => product.Units * product.Price).ToString("C"), "Based on current unit prices")
            ]
        }, "Reports");
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> CashFlow()
    {
        var transactions = await _context.CashTransactions
            .AsNoTracking()
            .OrderByDescending(transaction => transaction.TransactionDate)
            .ToListAsync();
        var income = transactions.Where(transaction => transaction.Type == "Income").Sum(transaction => transaction.Amount);
        var expenses = transactions.Where(transaction => transaction.Type == "Expense").Sum(transaction => transaction.Amount);

        return await RenderWorkspaceAsync(new WorkspacePageViewModel
        {
            Title = "Cash flow",
            Description = "Income and expenses recorded in the cash transaction ledger.",
            Columns = ["Type", "Description", "Reference", "Date", "Amount"],
            ResourceController = "CashTransactions",
            Rows = transactions.Select(transaction => new WorkspaceRow(transaction.Id, new[]
            {
                transaction.Type,
                transaction.Description,
                transaction.Reference ?? "—",
                transaction.TransactionDate.ToString("d"),
                transaction.Amount.ToString("C")
            })).ToList(),
            EmptyMessage = "No financial transactions have been added yet.",
            Metrics =
            [
                new WorkspaceMetric("Income", income.ToString("C"), "Recorded incoming cash"),
                new WorkspaceMetric("Expenses", expenses.ToString("C"), "Recorded outgoing cash"),
                new WorkspaceMetric("Net cash flow", (income - expenses).ToString("C"), "Income minus expenses")
            ]
        }, "CashFlow");
    }

    [Authorize(Policy = "StaffOrAdmin")]
    public async Task<IActionResult> Customers()
    {
        var customers = await _context.Customers
            .AsNoTracking()
            .OrderBy(customer => customer.Name)
            .ToListAsync();

        return await RenderWorkspaceAsync(new WorkspacePageViewModel
        {
            Title = "Customers",
            Description = "Customer records and contact information.",
            Columns = ["Customer", "Email", "Phone", "Address", "Added"],
            ResourceController = "Customers",
            Rows = customers.Select(customer => new WorkspaceRow(customer.Id, new[]
            {
                customer.Name,
                customer.Email,
                customer.Phone ?? "—",
                customer.Address ?? "—",
                customer.CreatedAt.ToString("d")
            })).ToList(),
            EmptyMessage = "No customers have been added yet.",
            Metrics =
            [
                new WorkspaceMetric("Customers", customers.Count.ToString("N0"), "Saved records")
            ]
        }, "Customers");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    private async Task<IActionResult> RenderWorkspaceAsync(WorkspacePageViewModel model, string activeAction)
    {
        ViewData["ActiveNav"] = activeAction;
        ViewData["ProductCount"] = await _context.Products.CountAsync();
        ViewData["Title"] = model.Title;
        return View("Workspace", model);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
