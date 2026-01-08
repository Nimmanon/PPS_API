using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WH.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Issues_Areas_AreaId",
                table: "Issues");

            migrationBuilder.DropForeignKey(
                name: "FK_Receives_Areas_AreaId",
                table: "Receives");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Areas_AreaId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_AreaId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Receives_AreaId",
                table: "Receives");

            migrationBuilder.DropIndex(
                name: "IX_Issues_AreaId",
                table: "Issues");

            migrationBuilder.DropColumn(
                name: "AreaId",
                table: "Stocks");

            migrationBuilder.DropColumn(
                name: "AreaId",
                table: "Receives");

            migrationBuilder.DropColumn(
                name: "AreaId",
                table: "Issues");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                table: "Receives",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                table: "Issues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_AreaId",
                table: "Stocks",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Receives_AreaId",
                table: "Receives",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Issues_AreaId",
                table: "Issues",
                column: "AreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Issues_Areas_AreaId",
                table: "Issues",
                column: "AreaId",
                principalTable: "Areas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Receives_Areas_AreaId",
                table: "Receives",
                column: "AreaId",
                principalTable: "Areas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_Areas_AreaId",
                table: "Stocks",
                column: "AreaId",
                principalTable: "Areas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
