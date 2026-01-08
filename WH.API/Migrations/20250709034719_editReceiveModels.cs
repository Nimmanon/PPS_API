using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WH.API.Migrations
{
    /// <inheritdoc />
    public partial class editReceiveModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeCode",
                table: "Receives",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EmployeeCode",
                table: "Issues",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeCode",
                table: "Receives");

            migrationBuilder.DropColumn(
                name: "EmployeeCode",
                table: "Issues");
        }
    }
}
