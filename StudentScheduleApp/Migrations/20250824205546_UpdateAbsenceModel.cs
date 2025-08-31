using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentScheduleApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAbsenceModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades");

            migrationBuilder.AlterColumn<int>(
                name: "ScheduleId",
                table: "Grades",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAbsent",
                table: "Absences",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LateMinutes",
                table: "Absences",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "IsAbsent",
                table: "Absences");

            migrationBuilder.DropColumn(
                name: "LateMinutes",
                table: "Absences");

            migrationBuilder.AlterColumn<int>(
                name: "ScheduleId",
                table: "Grades",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id");
        }
    }
}
