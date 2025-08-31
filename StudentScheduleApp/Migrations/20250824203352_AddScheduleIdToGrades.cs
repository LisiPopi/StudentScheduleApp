using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentScheduleApp.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduleIdToGrades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ScheduleId",
                table: "Grades",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Grades_ScheduleId",
                table: "Grades",
                column: "ScheduleId");

            // Не используем Cascade, чтобы избежать ошибок multiple cascade paths
            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }



        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
