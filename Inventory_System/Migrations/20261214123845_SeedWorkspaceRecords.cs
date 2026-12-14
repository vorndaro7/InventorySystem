using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Inventory_System.Migrations
{
    /// <inheritdoc />
    public partial class SeedWorkspaceRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cash_transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Type = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Reference = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TransactionDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_transactions", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Phone = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "shipments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ShipmentNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Destination = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ShippedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    ExpectedDelivery = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_shipments_products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "purchase_orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OrderDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ExpectedDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_purchase_orders_products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_orders_suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "cash_transactions",
                columns: new[] { "Id", "Amount", "Description", "Reference", "TransactionDate", "Type" },
                values: new object[,]
                {
                    { 1, 2450.00m, "Customer sale - River Market Demo", "INV-2026-021", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Income" },
                    { 2, 1500.00m, "Purchase order - Mekong Audio Supply", "PO-2026-031", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Expense" },
                    { 3, 1180.00m, "Customer sale - Sunrise Boutique Demo", "INV-2026-022", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Income" },
                    { 4, 675.00m, "Purchase order - Atelier Apparel Co.", "PO-2026-032", new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Expense" },
                    { 5, 920.00m, "Customer sale - North Star Retail Demo", "INV-2026-023", new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Income" },
                    { 6, 760.00m, "Purchase order - Urban Goods Wholesale", "PO-2026-033", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Expense" }
                });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "Id", "Address", "CreatedAt", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "Phnom Penh", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "buyer@river-market.example", "River Market Demo", "+855 00 100 001" },
                    { 2, "Siem Reap", new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "orders@sunrise-boutique.example", "Sunrise Boutique Demo", "+855 00 100 002" },
                    { 3, "Battambang", new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@north-star-retail.example", "North Star Retail Demo", "+855 00 100 003" },
                    { 4, "Kampot", new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "hello@lotus-corner.example", "Lotus Corner Shop Demo", "+855 00 100 004" },
                    { 5, "Phnom Penh", new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "purchasing@canvas-co.example", "Canvas & Co. Demo", "+855 00 100 005" }
                });

            migrationBuilder.InsertData(
                table: "shipments",
                columns: new[] { "Id", "Destination", "ExpectedDelivery", "ProductId", "Quantity", "ShipmentNumber", "ShippedAt", "Status" },
                values: new object[,]
                {
                    { 1, "River Market Demo, Phnom Penh", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 18, "SHP-2026-074", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Delivered" },
                    { 2, "North Star Retail Demo, Battambang", new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 12, "SHP-2026-075", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "In transit" },
                    { 3, "Sunrise Boutique Demo, Siem Reap", new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 24, "SHP-2026-076", new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Preparing" },
                    { 4, "Canvas & Co. Demo, Phnom Penh", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 40, "SHP-2026-077", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "In transit" }
                });

            migrationBuilder.InsertData(
                table: "suppliers",
                columns: new[] { "id", "address", "contact_email", "created_at", "name", "phone" },
                values: new object[,]
                {
                    { 1, "Phnom Penh", "orders@mekong-audio.example", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mekong Audio Supply", "+855 00 000 001" },
                    { 2, "Phnom Penh", "sales@atelier-apparel.example", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Atelier Apparel Co.", "+855 00 000 002" },
                    { 3, "Siem Reap", "hello@urban-goods.example", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Urban Goods Wholesale", "+855 00 000 003" },
                    { 4, "Battambang", "contact@general-trading.example", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "General Trading Demo", "+855 00 000 004" }
                });

            migrationBuilder.InsertData(
                table: "purchase_orders",
                columns: new[] { "Id", "ExpectedDate", "OrderDate", "OrderNumber", "ProductId", "Quantity", "Status", "SupplierId", "UnitCost" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "PO-2026-031", 6, 10, "In transit", 1, 150.00m },
                    { 2, new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "PO-2026-032", 5, 30, "Approved", 2, 22.50m },
                    { 3, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "PO-2026-033", 7, 20, "Received", 3, 38.00m },
                    { 4, new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "PO-2026-034", 9, 15, "Pending", 1, 32.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_cash_transactions_TransactionDate",
                table: "cash_transactions",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_customers_Email",
                table: "customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_purchase_orders_OrderNumber",
                table: "purchase_orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_purchase_orders_ProductId",
                table: "purchase_orders",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_orders_SupplierId",
                table: "purchase_orders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_shipments_ProductId",
                table: "shipments",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_shipments_ShipmentNumber",
                table: "shipments",
                column: "ShipmentNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cash_transactions");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "purchase_orders");

            migrationBuilder.DropTable(
                name: "shipments");

            migrationBuilder.DeleteData(
                table: "suppliers",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "suppliers",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "suppliers",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "suppliers",
                keyColumn: "id",
                keyValue: 4);
        }
    }
}
