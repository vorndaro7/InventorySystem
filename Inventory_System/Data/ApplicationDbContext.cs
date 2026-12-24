using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Inventory_System.Models;

namespace InventorySystem.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Supplier> Suppliers => Set<Supplier>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();

    public DbSet<Shipment> Shipments => Set<Shipment>();

    public DbSet<CashTransaction> CashTransactions => Set<CashTransaction>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Id).HasColumnName("id");
            entity.Property(category => category.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(category => category.Description).HasColumnName("description").HasMaxLength(255);
            entity.Property(category => category.CreatedAt).HasColumnName("created_at");
            entity.HasIndex(category => category.Name).HasDatabaseName("name").IsUnique();

            entity.HasData(
                new Category { Id = 1, Name = "Electronics", Description = "Electronic devices and audio equipment", CreatedAt = new DateTime(2026, 1, 1) },
                new Category { Id = 2, Name = "Apparel", Description = "Clothing and wearable items", CreatedAt = new DateTime(2026, 1, 1) },
                new Category { Id = 3, Name = "Accessories", Description = "Bags and personal accessories", CreatedAt = new DateTime(2026, 1, 1) }
            );
        });

        builder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Id).HasColumnName("id");
            entity.HasIndex(product => product.Sku).HasDatabaseName("sku").IsUnique();
            entity.HasIndex(product => product.CategoryId).HasDatabaseName("fk_products_category");
            entity.Property(product => product.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(product => product.Sku).HasColumnName("sku").HasMaxLength(100).IsRequired();
            entity.Property(product => product.Price).HasColumnName("price").HasPrecision(10, 2);
            entity.Property(product => product.Units).HasColumnName("stock_quantity").IsConcurrencyToken();
            entity.Property(product => product.LowStockThreshold).HasColumnName("low_stock_threshold");
            entity.Property(product => product.CategoryId).HasColumnName("category_id");
            entity.Property(product => product.SupplierId).HasColumnName("supplier_id");
            entity.Property(product => product.Location).HasColumnName("location").HasMaxLength(100).IsRequired();
            entity.Property(product => product.Icon).HasColumnName("icon").HasMaxLength(32).IsRequired();
            entity.Property(product => product.CreatedAt).HasColumnName("created_at");
            entity.Property(product => product.UpdatedAt).HasColumnName("updated_at");
            entity.Ignore(product => product.Status);
            entity.Ignore(product => product.Tone);

            entity.HasOne(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId)
                .HasConstraintName("fk_products_category")
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(product => product.SupplierId).HasDatabaseName("fk_products_supplier");
            entity.HasOne(product => product.Supplier)
                .WithMany(supplier => supplier.Products)
                .HasForeignKey(product => product.SupplierId)
                .HasConstraintName("fk_products_supplier")
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasData(
                new { Id = 1, Name = "Wireless Headphones", Sku = "HP-401", Price = 89.99m, Units = 1245, LowStockThreshold = 150, CategoryId = 1, Location = "Warehouse A", Icon = "headphones", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 2, Name = "Women's Pleated Dress", Sku = "HB-552", Price = 54.99m, Units = 346, LowStockThreshold = 150, CategoryId = 2, Location = "Warehouse B", Icon = "dress", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 3, Name = "Leather Handbag", Sku = "WD-218", Price = 129.99m, Units = 102, LowStockThreshold = 150, CategoryId = 3, Location = "Warehouse C", Icon = "bag", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 4, Name = "Graphic Sweatshirt", Sku = "SW-309", Price = 44.99m, Units = 246, LowStockThreshold = 150, CategoryId = 2, Location = "Warehouse D", Icon = "shirt", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 5, Name = "Kids Party Dress", Sku = "KD-114", Price = 39.99m, Units = 8, LowStockThreshold = 20, CategoryId = 2, Location = "Warehouse E", Icon = "dress", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 6, Name = "Studio Monitor Speaker", Sku = "AU-710", Price = 199.99m, Units = 0, LowStockThreshold = 25, CategoryId = 1, Location = "Warehouse A", Icon = "speaker", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 7, Name = "Canvas Travel Backpack", Sku = "BG-882", Price = 69.99m, Units = 58, LowStockThreshold = 100, CategoryId = 3, Location = "Warehouse C", Icon = "bag", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 8, Name = "Everyday Cotton Tee", Sku = "AP-205", Price = 24.99m, Units = 913, LowStockThreshold = 100, CategoryId = 2, Location = "Warehouse B", Icon = "shirt", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 9, Name = "Bluetooth Portable Speaker", Sku = "AU-825", Price = 59.99m, Units = 74, LowStockThreshold = 100, CategoryId = 1, Location = "Warehouse A", Icon = "speaker", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 10, Name = "Classic Leather Wallet", Sku = "AC-440", Price = 34.99m, Units = 520, LowStockThreshold = 100, CategoryId = 3, Location = "Warehouse C", Icon = "bag", CreatedAt = new DateTime(2026, 1, 1) },
                new { Id = 11, Name = "Running Performance Tee", Sku = "AP-316", Price = 29.99m, Units = 0, LowStockThreshold = 50, CategoryId = 2, Location = "Warehouse D", Icon = "shirt", CreatedAt = new DateTime(2026, 1, 1) }
            );
        });

        builder.Entity<Supplier>(entity =>
        {
            entity.ToTable("suppliers");
            entity.HasKey(supplier => supplier.Id);
            entity.Property(supplier => supplier.Id).HasColumnName("id");
            entity.Property(supplier => supplier.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(supplier => supplier.ContactEmail).HasColumnName("contact_email").HasMaxLength(150);
            entity.Property(supplier => supplier.Phone).HasColumnName("phone").HasMaxLength(50);
            entity.Property(supplier => supplier.Address).HasColumnName("address").HasMaxLength(255);
            entity.Property(supplier => supplier.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");

            entity.HasData(
                new Supplier { Id = 1, Name = "Mekong Audio Supply", ContactEmail = "orders@mekong-audio.example", Phone = "+855 00 000 001", Address = "Phnom Penh", CreatedAt = new DateTime(2026, 1, 1) },
                new Supplier { Id = 2, Name = "Atelier Apparel Co.", ContactEmail = "sales@atelier-apparel.example", Phone = "+855 00 000 002", Address = "Phnom Penh", CreatedAt = new DateTime(2026, 1, 1) },
                new Supplier { Id = 3, Name = "Urban Goods Wholesale", ContactEmail = "hello@urban-goods.example", Phone = "+855 00 000 003", Address = "Siem Reap", CreatedAt = new DateTime(2026, 1, 1) },
                new Supplier { Id = 4, Name = "General Trading Demo", ContactEmail = "contact@general-trading.example", Phone = "+855 00 000 004", Address = "Battambang", CreatedAt = new DateTime(2026, 1, 1) }
            );
        });

        builder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");
            entity.HasKey(customer => customer.Id);
            entity.Property(customer => customer.Name).HasMaxLength(150).IsRequired();
            entity.Property(customer => customer.Email).HasMaxLength(150).IsRequired();
            entity.Property(customer => customer.Phone).HasMaxLength(50);
            entity.Property(customer => customer.Address).HasMaxLength(255);
            entity.Property(customer => customer.CreatedAt).HasColumnType("datetime");
            entity.HasIndex(customer => customer.Email).IsUnique();

            entity.HasData(
                new Customer { Id = 1, Name = "River Market Demo", Email = "buyer@river-market.example", Phone = "+855 00 100 001", Address = "Phnom Penh", CreatedAt = new DateTime(2026, 2, 1) },
                new Customer { Id = 2, Name = "Sunrise Boutique Demo", Email = "orders@sunrise-boutique.example", Phone = "+855 00 100 002", Address = "Siem Reap", CreatedAt = new DateTime(2026, 3, 12) },
                new Customer { Id = 3, Name = "North Star Retail Demo", Email = "contact@north-star-retail.example", Phone = "+855 00 100 003", Address = "Battambang", CreatedAt = new DateTime(2026, 4, 8) },
                new Customer { Id = 4, Name = "Lotus Corner Shop Demo", Email = "hello@lotus-corner.example", Phone = "+855 00 100 004", Address = "Kampot", CreatedAt = new DateTime(2026, 5, 20) },
                new Customer { Id = 5, Name = "Canvas & Co. Demo", Email = "purchasing@canvas-co.example", Phone = "+855 00 100 005", Address = "Phnom Penh", CreatedAt = new DateTime(2026, 6, 5) }
            );
        });

        builder.Entity<PurchaseOrder>(entity =>
        {
            entity.ToTable("purchase_orders");
            entity.HasKey(order => order.Id);
            entity.Property(order => order.OrderNumber).HasMaxLength(32).IsRequired();
            entity.Property(order => order.UnitCost).HasPrecision(10, 2);
            entity.Property(order => order.Status).HasMaxLength(24).IsRequired();
            entity.Property(order => order.StockApplied).HasColumnName("stock_applied").HasDefaultValue(false);
            entity.Property(order => order.OrderDate).HasColumnType("datetime");
            entity.Property(order => order.ExpectedDate).HasColumnType("datetime");
            entity.HasIndex(order => order.OrderNumber).IsUnique();
            entity.HasOne(order => order.Supplier).WithMany(supplier => supplier.PurchaseOrders).HasForeignKey(order => order.SupplierId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(order => order.Product).WithMany(product => product.PurchaseOrders).HasForeignKey(order => order.ProductId).OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new PurchaseOrder { Id = 1, OrderNumber = "PO-2026-031", SupplierId = 1, ProductId = 6, Quantity = 10, UnitCost = 150.00m, Status = "In transit", OrderDate = new DateTime(2026, 12, 1), ExpectedDate = new DateTime(2026, 12, 20) },
                new PurchaseOrder { Id = 2, OrderNumber = "PO-2026-032", SupplierId = 2, ProductId = 5, Quantity = 30, UnitCost = 22.50m, Status = "Approved", OrderDate = new DateTime(2026, 12, 4), ExpectedDate = new DateTime(2026, 12, 22) },
                new PurchaseOrder { Id = 3, OrderNumber = "PO-2026-033", SupplierId = 3, ProductId = 7, Quantity = 20, UnitCost = 38.00m, Status = "Received", StockApplied = true, OrderDate = new DateTime(2026, 11, 28), ExpectedDate = new DateTime(2026, 12, 10) },
                new PurchaseOrder { Id = 4, OrderNumber = "PO-2026-034", SupplierId = 1, ProductId = 9, Quantity = 15, UnitCost = 32.00m, Status = "Pending", OrderDate = new DateTime(2026, 12, 10), ExpectedDate = new DateTime(2026, 12, 28) }
            );
        });

        builder.Entity<Shipment>(entity =>
        {
            entity.ToTable("shipments");
            entity.HasKey(shipment => shipment.Id);
            entity.Property(shipment => shipment.ShipmentNumber).HasMaxLength(32).IsRequired();
            entity.Property(shipment => shipment.Status).HasMaxLength(24).IsRequired();
            entity.Property(shipment => shipment.StockApplied).HasColumnName("stock_applied").HasDefaultValue(false);
            entity.Property(shipment => shipment.Destination).HasMaxLength(150).IsRequired();
            entity.Property(shipment => shipment.ShippedAt).HasColumnType("datetime");
            entity.Property(shipment => shipment.ExpectedDelivery).HasColumnType("datetime");
            entity.HasIndex(shipment => shipment.ShipmentNumber).IsUnique();
            entity.HasOne(shipment => shipment.Product).WithMany(product => product.Shipments).HasForeignKey(shipment => shipment.ProductId).OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Shipment { Id = 1, ShipmentNumber = "SHP-2026-074", ProductId = 1, Quantity = 18, Status = "Delivered", StockApplied = true, Destination = "River Market Demo, Phnom Penh", ShippedAt = new DateTime(2026, 12, 1), ExpectedDelivery = new DateTime(2026, 12, 4) },
                new Shipment { Id = 2, ShipmentNumber = "SHP-2026-075", ProductId = 10, Quantity = 12, Status = "In transit", StockApplied = true, Destination = "North Star Retail Demo, Battambang", ShippedAt = new DateTime(2026, 12, 8), ExpectedDelivery = new DateTime(2026, 12, 16) },
                new Shipment { Id = 3, ShipmentNumber = "SHP-2026-076", ProductId = 4, Quantity = 24, Status = "Preparing", Destination = "Sunrise Boutique Demo, Siem Reap", ShippedAt = new DateTime(2026, 12, 12), ExpectedDelivery = new DateTime(2026, 12, 19) },
                new Shipment { Id = 4, ShipmentNumber = "SHP-2026-077", ProductId = 8, Quantity = 40, Status = "In transit", StockApplied = true, Destination = "Canvas & Co. Demo, Phnom Penh", ShippedAt = new DateTime(2026, 12, 13), ExpectedDelivery = new DateTime(2026, 12, 18) }
            );
        });

        builder.Entity<CashTransaction>(entity =>
        {
            entity.ToTable("cash_transactions");
            entity.HasKey(transaction => transaction.Id);
            entity.Property(transaction => transaction.Type).HasMaxLength(16).IsRequired();
            entity.Property(transaction => transaction.Amount).HasPrecision(10, 2);
            entity.Property(transaction => transaction.Description).HasMaxLength(200).IsRequired();
            entity.Property(transaction => transaction.Reference).HasMaxLength(40);
            entity.Property(transaction => transaction.TransactionDate).HasColumnType("datetime");
            entity.HasIndex(transaction => transaction.TransactionDate);

            entity.HasData(
                new CashTransaction { Id = 1, Type = "Income", Amount = 2450.00m, Description = "Customer sale - River Market Demo", Reference = "INV-2026-021", TransactionDate = new DateTime(2026, 12, 2) },
                new CashTransaction { Id = 2, Type = "Expense", Amount = 1500.00m, Description = "Purchase order - Mekong Audio Supply", Reference = "PO-2026-031", TransactionDate = new DateTime(2026, 12, 3) },
                new CashTransaction { Id = 3, Type = "Income", Amount = 1180.00m, Description = "Customer sale - Sunrise Boutique Demo", Reference = "INV-2026-022", TransactionDate = new DateTime(2026, 12, 6) },
                new CashTransaction { Id = 4, Type = "Expense", Amount = 675.00m, Description = "Purchase order - Atelier Apparel Co.", Reference = "PO-2026-032", TransactionDate = new DateTime(2026, 12, 7) },
                new CashTransaction { Id = 5, Type = "Income", Amount = 920.00m, Description = "Customer sale - North Star Retail Demo", Reference = "INV-2026-023", TransactionDate = new DateTime(2026, 12, 11) },
                new CashTransaction { Id = 6, Type = "Expense", Amount = 760.00m, Description = "Purchase order - Urban Goods Wholesale", Reference = "PO-2026-033", TransactionDate = new DateTime(2026, 12, 12) }
            );
        });

        builder.Entity<Warehouse>(entity =>
        {
            entity.ToTable("warehouses");
            entity.HasKey(warehouse => warehouse.Id);
            entity.Property(warehouse => warehouse.Name).HasMaxLength(100).IsRequired();
            entity.Property(warehouse => warehouse.Address).HasMaxLength(255);
            entity.Property(warehouse => warehouse.CreatedAt).HasColumnType("datetime");
            entity.HasIndex(warehouse => warehouse.Name).IsUnique();

            entity.HasData(
                new Warehouse { Id = 1, Name = "Warehouse A", Address = "Phnom Penh", CreatedAt = new DateTime(2026, 1, 1) },
                new Warehouse { Id = 2, Name = "Warehouse B", Address = "Phnom Penh", CreatedAt = new DateTime(2026, 1, 1) },
                new Warehouse { Id = 3, Name = "Warehouse C", Address = "Siem Reap", CreatedAt = new DateTime(2026, 1, 1) },
                new Warehouse { Id = 4, Name = "Warehouse D", Address = "Battambang", CreatedAt = new DateTime(2026, 1, 1) },
                new Warehouse { Id = 5, Name = "Warehouse E", Address = "Kampot", CreatedAt = new DateTime(2026, 1, 1) }
            );
        });

        builder.Entity<StockTransaction>(entity =>
        {
            entity.ToTable("stock_transactions");
            entity.HasKey(transaction => transaction.Id);
            entity.Property(transaction => transaction.Id).HasColumnName("id");
            entity.Property(transaction => transaction.ProductId).HasColumnName("product_id");
            entity.Property(transaction => transaction.TransactionType).HasColumnName("transaction_type").HasColumnType("enum('IN','OUT')").IsRequired();
            entity.Property(transaction => transaction.Quantity).HasColumnName("quantity");
            entity.Property(transaction => transaction.Notes).HasColumnName("notes").HasMaxLength(255);
            entity.Property(transaction => transaction.UserId).HasColumnName("user_id").HasMaxLength(255);
            entity.Property(transaction => transaction.TransactionDate).HasColumnName("transaction_date").HasColumnType("datetime");
            entity.HasIndex(transaction => transaction.ProductId).HasDatabaseName("fk_transactions_product");
            entity.HasOne(transaction => transaction.Product)
                .WithMany(product => product.StockTransactions)
                .HasForeignKey(transaction => transaction.ProductId)
                .HasConstraintName("fk_transactions_product")
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("audit_logs");
            entity.HasKey(log => log.Id);
            entity.Property(log => log.Id).HasColumnName("id");
            entity.Property(log => log.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
            entity.Property(log => log.UserId).HasColumnName("user_id").HasMaxLength(255);
            entity.Property(log => log.UserName).HasColumnName("user_name").HasMaxLength(256);
            entity.Property(log => log.Action).HasColumnName("action").HasMaxLength(16).IsRequired();
            entity.Property(log => log.EntityName).HasColumnName("entity_name").HasMaxLength(64).IsRequired();
            entity.Property(log => log.EntityId).HasColumnName("entity_id");
            entity.Property(log => log.EntityLabel).HasColumnName("entity_label").HasMaxLength(200).IsRequired();
            entity.Property(log => log.Changes).HasColumnName("changes").HasColumnType("longtext");
            entity.HasIndex(log => log.CreatedAt).HasDatabaseName("ix_audit_logs_created_at");
            entity.HasIndex(log => new { log.EntityName, log.EntityId }).HasDatabaseName("ix_audit_logs_entity_name_entity_id");
        });
    }
}
