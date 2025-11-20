using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public enum StudentStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }

    public class Student
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(20)]
        public string StudentId { get; set; } = string.Empty; // STU01B001 format
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        
        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;
        
        // Calculated property for age
        public int Age => DateTime.Today.Year - DateOfBirth.Year - (DateTime.Today.DayOfYear < DateOfBirth.DayOfYear ? 1 : 0);
        
        [Required]
        public int ClassSectionId { get; set; }
        public ClassSection ClassSection { get; set; } = null!;
        
        // Helper property to get class number from ClassSection
        public int Class => ClassSection?.Class ?? 0;
        
        public bool UsesBusService { get; set; } = false;
        
        [Range(0, 100, ErrorMessage = "Distance must be between 0 and 100 km")]
        public double? DistanceFromSchool { get; set; } 
        [Required]
        [StringLength(200)]
        public string ParentName { get; set; } = string.Empty;
        
        [Required]
        [Phone]
        public string ParentContact { get; set; } = string.Empty;
        
        [EmailAddress]
        public string? ParentEmail { get; set; }
        
        [Required]
        [DataType(DataType.Date)]
        public DateTime AdmissionDate { get; set; }
        
        public StudentStatus Status { get; set; } = StudentStatus.Pending;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Foreign key to Parent User
        public int? ParentUserId { get; set; }
        public User? ParentUser { get; set; }
        
        // Navigation properties
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<BusServiceRequest> BusServiceRequests { get; set; } = new List<BusServiceRequest>();
        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}