using System.ComponentModel.DataAnnotations;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Support
{
    public class SupportTicketDto
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CreatedByUser { get; set; } = string.Empty;
        public int? StudentId { get; set; }
        public string? StudentName { get; set; }
        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }
        public string? AssignedToUser { get; set; }
        public string? Resolution { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    public class CreateSupportTicketDto
    {
        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        public int? StudentId { get; set; }

        [Required]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    }

    public class UpdateSupportTicketDto
    {
        [Required]
        public int TicketId { get; set; }

        public TicketStatus? Status { get; set; }
        public TicketPriority? Priority { get; set; }
        public int? AssignedToUserId { get; set; }

        [StringLength(2000)]
        public string? Resolution { get; set; }
    }
}