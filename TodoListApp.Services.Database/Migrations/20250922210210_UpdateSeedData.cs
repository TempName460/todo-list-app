using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class UpdateSeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaskStatudId",
                table: "Tasks");

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "Description", "EndDate", "StartDate", "Title", "TodoListId" },
                values: new object[] { 1, "Complete the final report for Q4", new DateTime(2025, 9, 24, 21, 2, 9, 981, DateTimeKind.Utc).AddTicks(295), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Finish project report", 1 });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "Description", "EndDate", "StartDate", "Title", "TodoListId" },
                values: new object[] { 2, "Slides for Monday meeting", new DateTime(2025, 9, 23, 21, 2, 9, 981, DateTimeKind.Utc).AddTicks(306), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Prepare meeting slides", 1 });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "Description", "EndDate", "StartDate", "Title", "TodoListId" },
                values: new object[] { 3, "Milk, eggs, bread", new DateTime(2025, 9, 25, 21, 2, 9, 981, DateTimeKind.Utc).AddTicks(310), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Buy groceries", 2 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AddColumn<int>(
                name: "TaskStatudId",
                table: "Tasks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
