using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WH.API.Migrations
{
    /// <inheritdoc />
    public partial class updatestock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 1);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
