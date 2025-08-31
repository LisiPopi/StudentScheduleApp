using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentScheduleApp.Migrations
{
    public partial class RemoveScheduleIdFromGrades : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Удаляем внешний ключ
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades");

            // Удаляем индекс
            migrationBuilder.DropIndex(
                name: "IX_Grades_ScheduleId",
                table: "Grades");

            // Удаляем колонку
            migrationBuilder.DropColumn(
                name: "ScheduleId",
                table: "Grades");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Добавляем колонку обратно
            migrationBuilder.AddColumn<int>(
                name: "ScheduleId",
                table: "Grades",
                type: "int",
                nullable: true);

            // Восстанавливаем индекс
            migrationBuilder.CreateIndex(
                name: "IX_Grades_ScheduleId",
                table: "Grades",
                column: "ScheduleId");

            // Восстанавливаем внешний ключ
            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id");
        }
    }
}
