using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Student_System.Migrations;

/// <inheritdoc />
public partial class _20261206214719_resource_and_homework_tables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "homeworks",
            schema: "EF",
            columns: table => new
            {
                HomeWorkId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ContentType = table.Column<int>(type: "int", nullable: false),
                SubmissionTime = table.Column<int>(type: "int", nullable: false),
                StudentId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_homeworks", x => x.HomeWorkId);
            });

        migrationBuilder.CreateTable(
            name: "resources",
            schema: "EF",
            columns: table => new
            {
                ResourceId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ResourceType = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_resources", x => x.ResourceId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "homeworks",
            schema: "EF");

        migrationBuilder.DropTable(
            name: "resources",
            schema: "EF");
    }
}
