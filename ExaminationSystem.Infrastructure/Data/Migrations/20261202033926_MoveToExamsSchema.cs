using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExaminationSystem.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoveToExamsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "exams");

            migrationBuilder.RenameTable(
                name: "Tenants",
                newName: "Tenants",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "TenantDomains",
                newName: "TenantDomains",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "Students",
                newName: "Students",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "StudentExamsAnswers",
                newName: "StudentExamsAnswers",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "StudentCourses",
                newName: "StudentCourses",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "RefreshTokens",
                newName: "RefreshTokens",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "Questions",
                newName: "Questions",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "Instructors",
                newName: "Instructors",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "Exams",
                newName: "Exams",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "ExamQuestions",
                newName: "ExamQuestions",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "ExamAttempts",
                newName: "ExamAttempts",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "Courses",
                newName: "Courses",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "Choices",
                newName: "Choices",
                newSchema: "exams");

            migrationBuilder.RenameTable(
                name: "AppUsers",
                newName: "AppUsers",
                newSchema: "exams");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Tenants",
                schema: "exams",
                newName: "Tenants");

            migrationBuilder.RenameTable(
                name: "TenantDomains",
                schema: "exams",
                newName: "TenantDomains");

            migrationBuilder.RenameTable(
                name: "Students",
                schema: "exams",
                newName: "Students");

            migrationBuilder.RenameTable(
                name: "StudentExamsAnswers",
                schema: "exams",
                newName: "StudentExamsAnswers");

            migrationBuilder.RenameTable(
                name: "StudentCourses",
                schema: "exams",
                newName: "StudentCourses");

            migrationBuilder.RenameTable(
                name: "RefreshTokens",
                schema: "exams",
                newName: "RefreshTokens");

            migrationBuilder.RenameTable(
                name: "Questions",
                schema: "exams",
                newName: "Questions");

            migrationBuilder.RenameTable(
                name: "Instructors",
                schema: "exams",
                newName: "Instructors");

            migrationBuilder.RenameTable(
                name: "Exams",
                schema: "exams",
                newName: "Exams");

            migrationBuilder.RenameTable(
                name: "ExamQuestions",
                schema: "exams",
                newName: "ExamQuestions");

            migrationBuilder.RenameTable(
                name: "ExamAttempts",
                schema: "exams",
                newName: "ExamAttempts");

            migrationBuilder.RenameTable(
                name: "Courses",
                schema: "exams",
                newName: "Courses");

            migrationBuilder.RenameTable(
                name: "Choices",
                schema: "exams",
                newName: "Choices");

            migrationBuilder.RenameTable(
                name: "AppUsers",
                schema: "exams",
                newName: "AppUsers");
        }
    }
}
