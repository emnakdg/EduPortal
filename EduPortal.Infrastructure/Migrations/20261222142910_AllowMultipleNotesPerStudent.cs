using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AllowMultipleNotesPerStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TeacherNotes_StudentId",
                table: "TeacherNotes");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherNotes_StudentId",
                table: "TeacherNotes",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TeacherNotes_StudentId",
                table: "TeacherNotes");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherNotes_StudentId",
                table: "TeacherNotes",
                column: "StudentId",
                unique: true);
        }
    }
}
