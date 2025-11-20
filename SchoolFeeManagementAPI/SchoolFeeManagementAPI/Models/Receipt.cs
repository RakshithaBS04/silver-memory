using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public class Receipt
    {
        public int Id { get; set; }
        
        [Required]
        public int PaymentId { get; set; }
        public Payment Payment { get; set; } = null!;
        
        [Required]
        [StringLength(50)]
        public string ReceiptNumber { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? FileUrl { get; set; }
        
        public long FileSize { get; set; }
        
        [StringLength(100)]
        public string ContentType { get; set; } = "application/pdf";
        
        public bool IsEmailSent { get; set; } = false;
        public DateTime? EmailSentAt { get; set; }
        
        public bool IsSMSSent { get; set; } = false;
        public DateTime? SMSSentAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}