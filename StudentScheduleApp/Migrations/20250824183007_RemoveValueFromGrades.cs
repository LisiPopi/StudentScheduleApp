using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentScheduleApp.Migrations
{
    /// <inheritdoc />
    public partial class RemoveValueFromGrades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Удаляем столбец Value из таблицы Grades
            migrationBuilder.DropColumn(
                name: "Value",
                table: "Grades");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Если нужно откатить миграцию, возвращаем столбец Value
            migrationBuilder.AddColumn<int>(
                name: "Value",
                table: "Grades",
                type: "int",
                nullable: true);
        }
    }
}
