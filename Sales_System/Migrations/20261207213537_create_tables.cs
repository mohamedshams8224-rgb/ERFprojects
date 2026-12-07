using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sales_System.Migrations;

/// <inheritdoc />
public partial class _20261207213537_create_tables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "EF");

        migrationBuilder.CreateTable(
            name: "customers",
            schema: "EF",
            columns: table => new
            {
                CustomerId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CreditCardNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "varchar(80)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_customers", x => x.CustomerId);
            });

        migrationBuilder.CreateTable(
            name: "products",
            schema: "EF",
            columns: table => new
            {
                ProductId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Price = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products", x => x.ProductId);
            });

        migrationBuilder.CreateTable(
            name: "Sales",
            schema: "EF",
            columns: table => new
            {
                SaleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CustomerId = table.Column<int>(type: "int", nullable: false),
                ProductId = table.Column<int>(type: "int", nullable: false),
                StoreId = table.Column<int>(type: "int", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sales", x => x.SaleId);
            });

        migrationBuilder.CreateTable(
            name: "stores",
            schema: "EF",
            columns: table => new
            {
                StoreId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stores", x => x.StoreId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "customers",
            schema: "EF");

        migrationBuilder.DropTable(
            name: "products",
            schema: "EF");

        migrationBuilder.DropTable(
            name: "Sales",
            schema: "EF");

        migrationBuilder.DropTable(
            name: "stores",
            schema: "EF");
    }
}
