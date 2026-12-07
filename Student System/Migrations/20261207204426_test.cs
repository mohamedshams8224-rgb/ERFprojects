using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Student_System.Migrations;

/// <inheritdoc />
public partial class _20261207204426_test : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Url",
            schema: "EF",
            table: "resources",
            type: "varchar(max)",
            unicode: false,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            schema: "EF",
            table: "resources",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Url",
            schema: "EF",
            table: "resources",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(max)",
            oldUnicode: false);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            schema: "EF",
            table: "resources",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50);
    }
}
