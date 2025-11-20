using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolFeeManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingPropertiesToModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FeeStructureId",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Month",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FeeType",
                table: "FeeStructures",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_FeeStructureId",
                table: "Payments",
                column: "FeeStructureId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_FeeStructures_FeeStructureId",
                table: "Payments",
                column: "FeeStructureId",
                principalTable: "FeeStructures",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_FeeStructures_FeeStructureId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_FeeStructureId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "FeeStructureId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Month",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "FeeType",
                table: "FeeStructures");
        }
    }
}
