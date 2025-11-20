using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public enum NotificationType
    {
        PaymentConfirmation = 1,
        PaymentReminder = 2,
        PaymentOverdue = 3,
        GeneralAnnouncement = 4,
        BusServiceUpdate = 5,
        TicketUpdate = 6
    }

    public enum NotificationStatus
    {
        Pending = 1,
        Sent = 2,
        Failed = 3
    }

    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;
        
        [Required]
        public NotificationType Type { get; set; }
        
        [Required]
        public int RecipientUserId { get; set; }
        public User RecipientUser { get; set; } = null!;
        
        public int? StudentId { get; set; }
        public Student? Student { get; set; }
        
        public bool SendEmail { get; set; } = true;
        public bool SendSms { get; set; } = false;
        
        public NotificationStatus EmailStatus { get; set; } = NotificationStatus.Pending;
        public NotificationStatus SmsStatus { get; set; } = NotificationStatus.Pending;
        
        [StringLength(500)]
        public string? EmailError { get; set; }
        
        [StringLength(500)]
        public string? SmsError { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? SentAt { get; set; }
        
        // For scheduled notifications
        public DateTime? ScheduledFor { get; set; }
        
        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }
    }
}