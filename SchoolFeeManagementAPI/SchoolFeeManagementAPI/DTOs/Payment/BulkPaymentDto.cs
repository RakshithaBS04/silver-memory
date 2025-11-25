using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.DTOs.Payment
{
    public class BulkPaymentDto
    {
        [Required]
        public List<int> StudentIds { get; set; } = new List<int>();
        
        [Required]
        public string FeeType { get; set; } = string.Empty;
        
        [Required]
        public string PaymentFrequency { get; set; } = string.Empty;
        
        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
        
        public int? PaymentMonth { get; set; }
        public int? PaymentYear { get; set; }
        public string? Notes { get; set; }
    }

    public class BulkPaymentResultDto
    {
        public int TotalStudents { get; set; }
        public int SuccessfulPayments { get; set; }
        public int FailedPayments { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public decimal TotalAmount { get; set; }
    }
}