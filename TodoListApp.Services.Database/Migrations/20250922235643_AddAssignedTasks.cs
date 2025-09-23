using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class AddAssignedTasks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaskAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskAssignments_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TaskAssignments",
                columns: new[] { "Id", "TaskId", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "user1" },
                    { 2, 2, "user1" },
                    { 3, 3, "user2" }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_TaskId",
                table: "TaskAssignments",
                column: "TaskId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskAssignments");

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 24, 21, 29, 32, 728, DateTimeKind.Utc).AddTicks(2664), new DateTime(2025, 9, 23, 3, 29, 32, 728, DateTimeKind.Local).AddTicks(2661) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 23, 21, 29, 32, 728, DateTimeKind.Utc).AddTicks(2679), new DateTime(2025, 9, 23, 3, 29, 32, 728, DateTimeKind.Local).AddTicks(2677) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 25, 21, 29, 32, 728, DateTimeKind.Utc).AddTicks(2684), new DateTime(2025, 9, 23, 3, 29, 32, 728, DateTimeKind.Local).AddTicks(2683) });
        }
    }
}
