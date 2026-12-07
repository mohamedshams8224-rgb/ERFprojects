using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Student_System.Migrations;

/// <inheritdoc />
public partial class _20261207211238_mapping_between_student_course_foreign_key : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_students_Courses_CourseId",
            schema: "EF",
            table: "students_Courses",
            column: "CourseId");

        migrationBuilder.AddForeignKey(
            name: "FK_students_Courses_courses_CourseId",
            schema: "EF",
            table: "students_Courses",
            column: "CourseId",
            principalSchema: "EF",
            principalTable: "courses",
            principalColumn: "CourseId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_students_Courses_students_StudentId",
            schema: "EF",
            table: "students_Courses",
            column: "StudentId",
            principalSchema: "EF",
            principalTable: "students",
            principalColumn: "StudentId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_students_Courses_courses_CourseId",
            schema: "EF",
            table: "students_Courses");

        migrationBuilder.DropForeignKey(
            name: "FK_students_Courses_students_StudentId",
            schema: "EF",
            table: "students_Courses");

        migrationBuilder.DropIndex(
            name: "IX_students_Courses_CourseId",
            schema: "EF",
            table: "students_Courses");
    }
}
