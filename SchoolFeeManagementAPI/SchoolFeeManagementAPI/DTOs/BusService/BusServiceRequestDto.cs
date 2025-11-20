using System.ComponentModel.DataAnnotations;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.BusService
{
    public class BusServiceRequestDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentId_Display { get; set; } = string.Empty;
        public BusServiceRequestType RequestType { get; set; }
        public BusServiceRequestStatus Status { get; set; }
        public double? NewDistanceFromSchool { get; set; }
        public string? Reason { get; set; }
        public string? AdminNotes { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string? ProcessedByUser { get; set; }
    }

    public class CreateBusServiceRequestDto : IValidatableObject
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public BusServiceRequestType RequestType { get; set; }
        
        [Range(0.1, 100)]
        public double? NewDistanceFromSchool { get; set; }
        
        [StringLength(500)]
        public string? Reason { get; set; }

        // Custom validation method
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if ((RequestType == BusServiceRequestType.Add || RequestType == BusServiceRequestType.Change) 
                && (!NewDistanceFromSchool.HasValue || NewDistanceFromSchool <= 0))
            {
                yield return new ValidationResult(
                    "Distance from school is required when adding or changing bus service.",
                    new[] { nameof(NewDistanceFromSchool) });
            }
        }
    }

    public class ProcessBusServiceRequestDto
    {
        [Required]
        public int RequestId { get; set; }
        
        [Required]
        public BusServiceRequestStatus Status { get; set; }
        
        [StringLength(500)]
        public string? AdminNotes { get; set; }
    }
}