using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WH.API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Issues_Units_UnitId",
                table: "Issues");

            migrationBuilder.DropForeignKey(
                name: "FK_Receives_Units_UnitId",
                table: "Receives");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Units_UnitId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_UnitId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Receives_UnitId",
                table: "Receives");

            migrationBuilder.DropIndex(
                name: "IX_Issues_UnitId",
                table: "Issues");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "Stocks");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "Receives");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "Issues");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "Receives",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "Issues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_UnitId",
                table: "Stocks",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Receives_UnitId",
                table: "Receives",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Issues_UnitId",
                table: "Issues",
                column: "UnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_Issues_Units_UnitId",
                table: "Issues",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Receives_Units_UnitId",
                table: "Receives",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_Units_UnitId",
                table: "Stocks",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
