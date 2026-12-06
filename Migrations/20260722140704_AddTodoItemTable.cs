using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoApp.Migrations
{
    /// <inheritdoc />
    public partial class AddTodoItemTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Todos_USers_USerId",
                table: "Todos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_USers",
                table: "USers");

            migrationBuilder.RenameTable(
                name: "USers",
                newName: "Users");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "TodoItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoItems", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Todos_Users_USerId",
                table: "Todos",
                column: "USerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Todos_Users_USerId",
                table: "Todos");

            migrationBuilder.DropTable(
                name: "TodoItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "USers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_USers",
                table: "USers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Todos_USers_USerId",
                table: "Todos",
                column: "USerId",
                principalTable: "USers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
