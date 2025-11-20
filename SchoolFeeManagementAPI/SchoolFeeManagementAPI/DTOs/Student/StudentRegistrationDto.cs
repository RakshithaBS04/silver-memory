using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.DTOs.Student
{
    public class StudentRegistrationDto : IValidatableObject
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Range(1, 12)]
        public int Class { get; set; }

        [Required]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;

        public bool UsesBusService { get; set; } = false;

        [Range(0, 100, ErrorMessage = "Distance must be between 0 and 100 km")]
        public double? DistanceFromSchool { get; set; }

        // Custom validation method
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (UsesBusService && (!DistanceFromSchool.HasValue || DistanceFromSchool <= 0))
            {
                yield return new ValidationResult(
                    "Distance from school is required when bus service is selected.",
                    new[] { nameof(DistanceFromSchool) });
            }
        }

        [Required]
        [StringLength(200)]
        public string ParentName { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string ParentContact { get; set; } = string.Empty;
        
        [EmailAddress]
        public string? ParentEmail { get; set; }

        [Required]
        public DateTime AdmissionDate { get; set; }
    }
}