using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public enum TicketStatus
    {
        Open = 1,
        InProgress = 2,
        Resolved = 3,
        Closed = 4
    }

    public enum TicketPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Urgent = 4
    }

    public class SupportTicket
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;
        
        public int? StudentId { get; set; }
        public Student? Student { get; set; }
        
        [Required]
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        
        [Required]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        
        public int? AssignedToUserId { get; set; }
        public User? AssignedToUser { get; set; }
        
        [StringLength(2000)]
        public string? Resolution { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }
    }
}