using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WH.API.Migrations
{
    /// <inheritdoc />
    public partial class addStatusValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Value",
                table: "Statuses",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Value",
                table: "Statuses");
        }
    }
}
