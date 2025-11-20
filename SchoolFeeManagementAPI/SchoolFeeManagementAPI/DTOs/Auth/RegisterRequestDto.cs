 using System.ComponentModel.DataAnnotations;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Auth
{
    public class RegisterRequestDto
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        // For Staff registration
        public int? ClassSectionId { get; set; }
        
        // For Parent registration - Student ID to link with
        public string? StudentId { get; set; }
        
        // Bus service information for parent registration
        public bool UsesBusService { get; set; } = false;
        public double DistanceFromSchool { get; set; } = 0;
    }
}