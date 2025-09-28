using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class AddTags : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TagEntityTaskEntity");

            migrationBuilder.CreateTable(
                name: "TaskTagEntity",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    TagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskTagEntity", x => new { x.TaskId, x.TagId });
                    table.ForeignKey(
                        name: "FK_TaskTagEntity_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskTagEntity_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Urgent" },
                    { 2, "Home" },
                    { 3, "Work" }
                });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 29, 21, 32, 44, 744, DateTimeKind.Utc).AddTicks(7456), new DateTime(2025, 9, 28, 3, 32, 44, 744, DateTimeKind.Local).AddTicks(7455) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 28, 21, 32, 44, 744, DateTimeKind.Utc).AddTicks(7460), new DateTime(2025, 9, 28, 3, 32, 44, 744, DateTimeKind.Local).AddTicks(7459) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 30, 21, 32, 44, 744, DateTimeKind.Utc).AddTicks(7461), new DateTime(2025, 9, 28, 3, 32, 44, 744, DateTimeKind.Local).AddTicks(7461) });

            migrationBuilder.InsertData(
                table: "TaskTagEntity",
                columns: new[] { "TagId", "TaskId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 1, 3 },
                    { 2, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TaskTagEntity_TagId",
                table: "TaskTagEntity",
                column: "TagId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskTagEntity");

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.CreateTable(
                name: "TagEntityTaskEntity",
                columns: table => new
                {
                    TagsId = table.Column<int>(type: "int", nullable: false),
                    TasksId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TagEntityTaskEntity", x => new { x.TagsId, x.TasksId });
                    table.ForeignKey(
                        name: "FK_TagEntityTaskEntity_Tags_TagsId",
                        column: x => x.TagsId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TagEntityTaskEntity_Tasks_TasksId",
                        column: x => x.TasksId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 29, 21, 4, 45, 332, DateTimeKind.Utc).AddTicks(7835), new DateTime(2025, 9, 28, 3, 4, 45, 332, DateTimeKind.Local).AddTicks(7834) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 28, 21, 4, 45, 332, DateTimeKind.Utc).AddTicks(7840), new DateTime(2025, 9, 28, 3, 4, 45, 332, DateTimeKind.Local).AddTicks(7839) });

            migrationBuilder.UpdateData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2025, 9, 30, 21, 4, 45, 332, DateTimeKind.Utc).AddTicks(7842), new DateTime(2025, 9, 28, 3, 4, 45, 332, DateTimeKind.Local).AddTicks(7841) });

            migrationBuilder.CreateIndex(
                name: "IX_TagEntityTaskEntity_TasksId",
                table: "TagEntityTaskEntity",
                column: "TasksId");
        }
    }
}
