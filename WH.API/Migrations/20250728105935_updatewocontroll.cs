using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WH.API.Migrations
{
    /// <inheritdoc />
    public partial class updatewocontroll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Statuses_StatusId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_StatusId",
                table: "Stocks");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Stocks");

            migrationBuilder.CreateTable(
                name: "WoControls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Wo = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    InputBy = table.Column<int>(type: "int", nullable: true),
                    InputDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifyBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WoControls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WoControls_Statuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Statuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WoControls_StatusId",
                table: "WoControls",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WoControls");

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_StatusId",
                table: "Stocks",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_Statuses_StatusId",
                table: "Stocks",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
