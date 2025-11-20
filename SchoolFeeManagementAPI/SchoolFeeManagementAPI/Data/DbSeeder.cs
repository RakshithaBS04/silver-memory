using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Models;
using BCrypt.Net;

namespace SchoolFeeManagementAPI.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(SchoolFeeDbContext context)
        {
            await context.Database.EnsureCreatedAsync();

            // Seed Admin User
            if (!await context.Users.AnyAsync(u => u.Role == UserRole.Admin))
            {
                var adminUser = new User
                {
                    FirstName = "System",
                    LastName = "Administrator",
                    Email = "admin@school.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRole.Admin,
                    PhoneNumber = "9812786354",
                    IsApproved = true,
                    CreatedAt = DateTime.Now
                };

                context.Users.Add(adminUser);
                await context.SaveChangesAsync();
            }

            // Seed Class Sections
            if (!await context.ClassSections.AnyAsync())
            {
                var classSections = new List<ClassSection>();
                
                for (int classNum = 1; classNum <= 12; classNum++)
                {
                    var sections = new[] { "A", "B", "C" };
                    foreach (var section in sections)
                    {
                        classSections.Add(new ClassSection
                        {
                            Class = classNum,
                            Section = section,
                            TotalStudents = 0
                        });
                    }
                }

                context.ClassSections.AddRange(classSections);
                await context.SaveChangesAsync();
            }

            // Seed Fee Structures
            if (!await context.FeeStructures.AnyAsync())
            {
                var classSections = await context.ClassSections.ToListAsync();
                var feeStructures = new List<FeeStructure>();

                foreach (var classSection in classSections)
                {
                    // Different fee structure based on class
                    decimal tuitionFee = classSection.Class switch
                    {
                        <= 5 => 25000,
                        <= 8 => 35000,
                        <= 10 => 45000,
                        _ => 55000
                    };

                    decimal libraryFee = classSection.Class switch
                    {
                        <= 5 => 2000,
                        <= 8 => 3000,
                        <= 10 => 4000,
                        _ => 5000
                    };

                    feeStructures.Add(new FeeStructure
                    {
                        ClassSectionId = classSection.Id,
                        TuitionFee = tuitionFee,
                        LibraryFee = libraryFee,
                        BusFeeUnder5Km = 8000,
                        BusFee5To10Km = 15000,
                        BusFee10To20Km = 20000,
                        BusFeeAbove20Km = 30000,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    });
                }

                context.FeeStructures.AddRange(feeStructures);
                await context.SaveChangesAsync();
            }

        }
    }
}