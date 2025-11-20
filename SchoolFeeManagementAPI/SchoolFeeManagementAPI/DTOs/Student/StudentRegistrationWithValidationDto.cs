using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.DTOs.Student
{
    public class StudentRegistrationWithValidationDto : IValidatableObject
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
        [Range(1, 12)]
        public int Class { get; set; }

        [Required]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;

        public bool UsesBusService { get; set; } = false;

        [Range(0.1, 100, ErrorMessage = "Distance must be between 0.1 and 100 km")]
        public double? DistanceFromSchool { get; set; }

        [Required]
        [StringLength(200)]
        public string ParentName { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string ParentContact { get; set; } = string.Empty;

        [Required]
        public DateTime AdmissionDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var results = new List<ValidationResult>();

            // Validate bus service and distance
            if (UsesBusService)
            {
                if (!DistanceFromSchool.HasValue)
                {
                    results.Add(new ValidationResult(
                        "Distance from school is required when bus service is selected.",
                        new[] { nameof(DistanceFromSchool) }));
                }
                else if (DistanceFromSchool <= 0)
                {
                    results.Add(new ValidationResult(
                        "Distance from school must be greater than 0.",
                        new[] { nameof(DistanceFromSchool) }));
                }
                else if (DistanceFromSchool > 100)
                {
                    results.Add(new ValidationResult(
                        "Distance from school cannot exceed 100 km.",
                        new[] { nameof(DistanceFromSchool) }));
                }
            }

            // Validate age (student should be between 3-20 years old)
            var age = DateTime.Today.Year - DateOfBirth.Year;
            if (DateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;
            
            if (age < 3 || age > 20)
            {
                results.Add(new ValidationResult(
                    "Student age must be between 3 and 20 years.",
                    new[] { nameof(DateOfBirth) }));
            }

            // Validate admission date (should not be in future)
            if (AdmissionDate.Date > DateTime.Today)
            {
                results.Add(new ValidationResult(
                    "Admission date cannot be in the future.",
                    new[] { nameof(AdmissionDate) }));
            }

            return results;
        }
    }
}