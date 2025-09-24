using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class RemoveOwnerIdFromTodoList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 26, 18, 2, 55, 616, DateTimeKind.Utc).AddTicks(266), new DateTime(2025, 9, 25, 0, 2, 55, 616, DateTimeKind.Local).AddTicks(264) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 25, 18, 2, 55, 616, DateTimeKind.Utc).AddTicks(279), new DateTime(2025, 9, 25, 0, 2, 55, 616, DateTimeKind.Local).AddTicks(278) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 27, 18, 2, 55, 616, DateTimeKind.Utc).AddTicks(283), new DateTime(2025, 9, 25, 0, 2, 55, 616, DateTimeKind.Local).AddTicks(282) });

            migrationBuilder.UpdateData(
                table: "TodoLists",
                keyColumn: "Id",
                keyValue: 1,
                column: "StartDate",
                value: new DateTime(2025, 9, 25, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "TodoLists",
                keyColumn: "Id",
                keyValue: 2,
                column: "StartDate",
                value: new DateTime(2025, 9, 25, 0, 0, 0, 0, DateTimeKind.Local));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 26, 17, 54, 59, 326, DateTimeKind.Utc).AddTicks(5985), new DateTime(2025, 9, 24, 23, 54, 59, 326, DateTimeKind.Local).AddTicks(5984) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 25, 17, 54, 59, 326, DateTimeKind.Utc).AddTicks(5990), new DateTime(2025, 9, 24, 23, 54, 59, 326, DateTimeKind.Local).AddTicks(5990) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 27, 17, 54, 59, 326, DateTimeKind.Utc).AddTicks(5992), new DateTime(2025, 9, 24, 23, 54, 59, 326, DateTimeKind.Local).AddTicks(5991) });

            migrationBuilder.UpdateData(
                table: "TodoLists",
                keyColumn: "Id",
                keyValue: 1,
                column: "StartDate",
                value: new DateTime(2025, 9, 24, 0, 0, 0, 0, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "TodoLists",
                keyColumn: "Id",
                keyValue: 2,
                column: "StartDate",
                value: new DateTime(2025, 9, 24, 0, 0, 0, 0, DateTimeKind.Local));
        }
    }
}
