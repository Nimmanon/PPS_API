using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WH.API.Migrations
{
    /// <inheritdoc />
    public partial class addIssueQtywithControll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsIssued",
                table: "WoControls",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "IssueQty",
                table: "WoControls",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Qty",
                table: "WoControls",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsIssued",
                table: "WoControls");

            migrationBuilder.DropColumn(
                name: "IssueQty",
                table: "WoControls");

            migrationBuilder.DropColumn(
                name: "Qty",
                table: "WoControls");
        }
    }
}
