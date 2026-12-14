using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Inventory_System.Migrations
{
    /// <inheritdoc />
    public partial class AddWarehouseRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "warehouses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_warehouses", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "warehouses",
                columns: new[] { "Id", "Address", "CreatedAt", "Name" },
                values: new object[,]
                {
                    { 1, "Phnom Penh", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Warehouse A" },
                    { 2, "Phnom Penh", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Warehouse B" },
                    { 3, "Siem Reap", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Warehouse C" },
                    { 4, "Battambang", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Warehouse D" },
                    { 5, "Kampot", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Warehouse E" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_warehouses_Name",
                table: "warehouses",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "warehouses");
        }
    }
}
