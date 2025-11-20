using System.ComponentModel.DataAnnotations;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Common
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public string RecipientName { get; set; } = string.Empty;
        public string? StudentName { get; set; }
        public bool SendEmail { get; set; }
        public bool SendSms { get; set; }
        public NotificationStatus EmailStatus { get; set; }
        public NotificationStatus SmsStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ScheduledFor { get; set; }
        public bool IsRead { get; set; }
    }

    public class CreateNotificationDto
    {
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

        public int? StudentId { get; set; }
        public bool SendEmail { get; set; } = true;
        public bool SendSms { get; set; } = false;
        public DateTime? ScheduledFor { get; set; }
    }

    public class BulkNotificationDto
    {
        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        [Required]
        public NotificationType Type { get; set; }

        [Required]
        public List<int> RecipientUserIds { get; set; } = new List<int>();

        public bool SendEmail { get; set; } = true;
        public bool SendSms { get; set; } = false;
        public DateTime? ScheduledFor { get; set; }
    }

    public class GeneralAnnouncementDto
    {
        [Required]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        public bool SendToParents { get; set; } = true;
        public bool SendToStaff { get; set; } = true;
        public bool SendEmail { get; set; } = true;
        public bool SendSms { get; set; } = false;
        public DateTime? ScheduledFor { get; set; }
    }

    public class PaymentConfirmationDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal PaymentAmount { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ReceiptNumber { get; set; } = string.Empty;

        public bool SendEmail { get; set; } = true;
        public bool SendSms { get; set; } = true;
    }
}