using InventorySystem.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory_System.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261221120000_TrackStockMovements")]
    public partial class TrackStockMovements : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "stock_applied",
                table: "purchase_orders",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "stock_applied",
                table: "shipments",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("UPDATE purchase_orders SET stock_applied = 1 WHERE Status = 'Received'");
            migrationBuilder.Sql("UPDATE shipments SET stock_applied = 1 WHERE Status IN ('In transit', 'Delivered')");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "stock_applied", table: "purchase_orders");
            migrationBuilder.DropColumn(name: "stock_applied", table: "shipments");
        }
    }
}
