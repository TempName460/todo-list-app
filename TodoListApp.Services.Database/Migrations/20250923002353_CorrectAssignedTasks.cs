using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class CorrectAssignedTasks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 25, 0, 23, 53, 732, DateTimeKind.Utc).AddTicks(1626), new DateTime(2025, 9, 23, 6, 23, 53, 732, DateTimeKind.Local).AddTicks(1625) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 24, 0, 23, 53, 732, DateTimeKind.Utc).AddTicks(1636), new DateTime(2025, 9, 23, 6, 23, 53, 732, DateTimeKind.Local).AddTicks(1635) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 26, 0, 23, 53, 732, DateTimeKind.Utc).AddTicks(1637), new DateTime(2025, 9, 23, 6, 23, 53, 732, DateTimeKind.Local).AddTicks(1637) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 24, 23, 56, 43, 330, DateTimeKind.Utc).AddTicks(1393), new DateTime(2025, 9, 23, 5, 56, 43, 330, DateTimeKind.Local).AddTicks(1393) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 23, 23, 56, 43, 330, DateTimeKind.Utc).AddTicks(1403), new DateTime(2025, 9, 23, 5, 56, 43, 330, DateTimeKind.Local).AddTicks(1403) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 25, 23, 56, 43, 330, DateTimeKind.Utc).AddTicks(1404), new DateTime(2025, 9, 23, 5, 56, 43, 330, DateTimeKind.Local).AddTicks(1404) });
        }
    }
}
