using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sales_System.Migrations;

/// <inheritdoc />
public partial class _20261207214041_makeforeign_keys_and_make_relationships : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Sales_CustomerId",
            schema: "EF",
            table: "Sales",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_ProductId",
            schema: "EF",
            table: "Sales",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_StoreId",
            schema: "EF",
            table: "Sales",
            column: "StoreId");

        migrationBuilder.AddForeignKey(
            name: "FK_Sales_customers_CustomerId",
            schema: "EF",
            table: "Sales",
            column: "CustomerId",
            principalSchema: "EF",
            principalTable: "customers",
            principalColumn: "CustomerId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Sales_products_ProductId",
            schema: "EF",
            table: "Sales",
            column: "ProductId",
            principalSchema: "EF",
            principalTable: "products",
            principalColumn: "ProductId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Sales_stores_StoreId",
            schema: "EF",
            table: "Sales",
            column: "StoreId",
            principalSchema: "EF",
            principalTable: "stores",
            principalColumn: "StoreId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Sales_customers_CustomerId",
            schema: "EF",
            table: "Sales");

        migrationBuilder.DropForeignKey(
            name: "FK_Sales_products_ProductId",
            schema: "EF",
            table: "Sales");

        migrationBuilder.DropForeignKey(
            name: "FK_Sales_stores_StoreId",
            schema: "EF",
            table: "Sales");

        migrationBuilder.DropIndex(
            name: "IX_Sales_CustomerId",
            schema: "EF",
            table: "Sales");

        migrationBuilder.DropIndex(
            name: "IX_Sales_ProductId",
            schema: "EF",
            table: "Sales");

        migrationBuilder.DropIndex(
            name: "IX_Sales_StoreId",
            schema: "EF",
            table: "Sales");
    }
}
