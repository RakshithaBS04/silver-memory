using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolFeeManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLateFeeToPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LateDays",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "LateFee",
                table: "Payments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LateDays",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "LateFee",
                table: "Payments");
        }
    }
}
