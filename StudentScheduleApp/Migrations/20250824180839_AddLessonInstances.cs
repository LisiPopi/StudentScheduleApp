using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentScheduleApp.Migrations
{
    public partial class AddLessonInstances : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Удаляем старый FK
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades");

            // Переименовываем колонку Date -> CreatedAt
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "Grades",
                newName: "CreatedAt");

            // Делаем ScheduleId nullable
            migrationBuilder.AlterColumn<int>(
                name: "ScheduleId",
                table: "Grades",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // Добавляем LessonInstanceId
            migrationBuilder.AddColumn<int>(
                name: "LessonInstanceId",
                table: "Grades",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Создаём таблицу LessonInstances
            migrationBuilder.CreateTable(
                name: "LessonInstances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScheduleId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCancelled = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonInstances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LessonInstances_Schedules_ScheduleId",
                        column: x => x.ScheduleId,
                        principalTable: "Schedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade); // оставляем Cascade только здесь
                });

            // Индексы
            migrationBuilder.CreateIndex(
                name: "IX_Grades_LessonInstanceId",
                table: "Grades",
                column: "LessonInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonInstances_ScheduleId",
                table: "LessonInstances",
                column: "ScheduleId");

            // FK Grades → LessonInstances (Restrict, чтобы убрать multiple cascade paths)
            migrationBuilder.AddForeignKey(
                name: "FK_Grades_LessonInstances_LessonInstanceId",
                table: "Grades",
                column: "LessonInstanceId",
                principalTable: "LessonInstances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // FK Grades → Schedules (оставляем как есть)
            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_LessonInstances_LessonInstanceId",
                table: "Grades");

            migrationBuilder.DropForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades");

            migrationBuilder.DropTable(
                name: "LessonInstances");

            migrationBuilder.DropIndex(
                name: "IX_Grades_LessonInstanceId",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "LessonInstanceId",
                table: "Grades");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Grades",
                newName: "Date");

            migrationBuilder.AlterColumn<int>(
                name: "ScheduleId",
                table: "Grades",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Schedules_ScheduleId",
                table: "Grades",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
