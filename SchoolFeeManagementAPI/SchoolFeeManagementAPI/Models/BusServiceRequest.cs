using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public enum BusServiceRequestType
    {
        Add = 1,
        Remove = 2,
        Change = 3
    }

    public enum BusServiceRequestStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }

    public class BusServiceRequest
    {
        public int Id { get; set; }
        
        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        
        [Required]
        public BusServiceRequestType RequestType { get; set; }
        
        [Required]
        public BusServiceRequestStatus Status { get; set; } = BusServiceRequestStatus.Pending;
        
        [Range(0.1, 100, ErrorMessage = "Distance must be between 0.1 and 100 km")]
        public double? NewDistanceFromSchool { get; set; } // for Add/Change requests
        
        [StringLength(500)]
        public string? Reason { get; set; }
        
        [StringLength(500)]
        public string? AdminNotes { get; set; }
        
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? ProcessedDate { get; set; }
        
        public int? ProcessedByUserId { get; set; }
        public User? ProcessedByUser { get; set; }
    }
}