using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Student_System.Migrations;

/// <inheritdoc />
public partial class _20261207210408_add_foreign_keys : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_resources_CourseId",
            schema: "EF",
            table: "resources",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_homeworks_CourseId",
            schema: "EF",
            table: "homeworks",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_homeworks_StudentId",
            schema: "EF",
            table: "homeworks",
            column: "StudentId");

        migrationBuilder.AddForeignKey(
            name: "FK_homeworks_courses_CourseId",
            schema: "EF",
            table: "homeworks",
            column: "CourseId",
            principalSchema: "EF",
            principalTable: "courses",
            principalColumn: "CourseId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_homeworks_students_StudentId",
            schema: "EF",
            table: "homeworks",
            column: "StudentId",
            principalSchema: "EF",
            principalTable: "students",
            principalColumn: "StudentId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_resources_courses_CourseId",
            schema: "EF",
            table: "resources",
            column: "CourseId",
            principalSchema: "EF",
            principalTable: "courses",
            principalColumn: "CourseId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_homeworks_courses_CourseId",
            schema: "EF",
            table: "homeworks");

        migrationBuilder.DropForeignKey(
            name: "FK_homeworks_students_StudentId",
            schema: "EF",
            table: "homeworks");

        migrationBuilder.DropForeignKey(
            name: "FK_resources_courses_CourseId",
            schema: "EF",
            table: "resources");

        migrationBuilder.DropIndex(
            name: "IX_resources_CourseId",
            schema: "EF",
            table: "resources");

        migrationBuilder.DropIndex(
            name: "IX_homeworks_CourseId",
            schema: "EF",
            table: "homeworks");

        migrationBuilder.DropIndex(
            name: "IX_homeworks_StudentId",
            schema: "EF",
            table: "homeworks");
    }
}
