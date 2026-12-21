using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory_System.Migrations
{
    /// <inheritdoc />
    public partial class AlignInventorySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_suppliers_SupplierId",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "FK_StockTransaction_products_ProductId",
                table: "StockTransaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StockTransaction",
                table: "StockTransaction");

            migrationBuilder.RenameTable(
                name: "StockTransaction",
                newName: "stock_transactions");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "products",
                newName: "supplier_id");

            migrationBuilder.RenameIndex(
                name: "IX_products_SupplierId",
                table: "products",
                newName: "fk_products_supplier");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "stock_transactions",
                newName: "quantity");

            migrationBuilder.RenameColumn(
                name: "Notes",
                table: "stock_transactions",
                newName: "notes");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "stock_transactions",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "stock_transactions",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TransactionType",
                table: "stock_transactions",
                newName: "transaction_type");

            migrationBuilder.RenameColumn(
                name: "TransactionDate",
                table: "stock_transactions",
                newName: "transaction_date");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "stock_transactions",
                newName: "product_id");

            migrationBuilder.RenameIndex(
                name: "IX_StockTransaction_ProductId",
                table: "stock_transactions",
                newName: "fk_transactions_product");

            migrationBuilder.AlterColumn<string>(
                name: "transaction_type",
                table: "stock_transactions",
                type: "enum('IN','OUT')",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_stock_transactions",
                table: "stock_transactions",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_products_supplier",
                table: "products",
                column: "supplier_id",
                principalTable: "suppliers",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_transactions_product",
                table: "stock_transactions",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_products_supplier",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_transactions_product",
                table: "stock_transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_stock_transactions",
                table: "stock_transactions");

            migrationBuilder.RenameTable(
                name: "stock_transactions",
                newName: "StockTransaction");

            migrationBuilder.RenameColumn(
                name: "supplier_id",
                table: "products",
                newName: "SupplierId");

            migrationBuilder.RenameIndex(
                name: "fk_products_supplier",
                table: "products",
                newName: "IX_products_SupplierId");

            migrationBuilder.RenameColumn(
                name: "quantity",
                table: "StockTransaction",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "notes",
                table: "StockTransaction",
                newName: "Notes");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "StockTransaction",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "StockTransaction",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "transaction_type",
                table: "StockTransaction",
                newName: "TransactionType");

            migrationBuilder.RenameColumn(
                name: "transaction_date",
                table: "StockTransaction",
                newName: "TransactionDate");

            migrationBuilder.RenameColumn(
                name: "product_id",
                table: "StockTransaction",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "fk_transactions_product",
                table: "StockTransaction",
                newName: "IX_StockTransaction_ProductId");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionType",
                table: "StockTransaction",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "enum('IN','OUT')")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StockTransaction",
                table: "StockTransaction",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_products_suppliers_SupplierId",
                table: "products",
                column: "SupplierId",
                principalTable: "suppliers",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockTransaction_products_ProductId",
                table: "StockTransaction",
                column: "ProductId",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
