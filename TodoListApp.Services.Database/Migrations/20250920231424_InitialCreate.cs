using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoListApp.Services.Database.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            _ = migrationBuilder.CreateTable(
                name: "TodoLists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OwnerId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                },
                constraints: table =>
                {
                    _ = table.PrimaryKey("PK_TodoLists", x => x.Id);
                });

            _ = migrationBuilder.InsertData(
                table: "TodoLists",
                columns: new[] { "Id", "Description", "OwnerId", "StartDate", "Title" },
                values: new object[] { 1, "This is seeded data.", string.Empty, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sample List" });

            _ = migrationBuilder.InsertData(
                table: "TodoLists",
                columns: new[] { "Id", "Description", "OwnerId", "StartDate", "Title" },
                values: new object[] { 2, "Buy milk, eggs, bread", string.Empty, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Groceries" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            _ = migrationBuilder.DropTable(
                name: "TodoLists");
        }
    }
}
