using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolFeeManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDateTimeToLocalTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // This migration documents the change from DateTime.UtcNow to DateTime.Now
            // in application code. No database schema changes are required.
            // The change affects:
            // - Default values in C# models (User.CreatedAt, Student.CreatedAt, Payment.CreatedAt/UpdatedAt)
            // - Service logic using DateTime.Now instead of DateTime.UtcNow
            // - Seeder data generation using local time
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No database changes to revert
        }
    }
}