using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentScheduleApp.Migrations
{
    public partial class RemoveSubjectFromTeacher : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Удаляем колонку Subject из таблицы Teachers
            migrationBuilder.DropColumn(
                name: "Subject",
                table: "Teachers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // В случае отката добавляем колонку обратно
            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "Teachers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
