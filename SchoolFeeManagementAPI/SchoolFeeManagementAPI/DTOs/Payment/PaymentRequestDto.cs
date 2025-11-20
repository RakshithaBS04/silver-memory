using System.ComponentModel.DataAnnotations;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Payment
{
    public class PaymentRequestDto
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public string FeeType { get; set; } = string.Empty;
        
        [Required]
        public string PaymentFrequency { get; set; } = string.Empty;
        
        public List<int>? SelectedMonths { get; set; }
        public int? PaymentYear { get; set; }
        
        public string? Notes { get; set; }
    }

    public class OnlinePaymentDto
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public List<PaymentItemDto> PaymentItems { get; set; } = new();
        
        public string? Notes { get; set; }
    }

    public class PaymentItemDto
    {
        public string FeeType { get; set; } = string.Empty;
        public string PaymentFrequency { get; set; } = string.Empty;
        public int? Month { get; set; }
        public int? Year { get; set; }
        public decimal Amount { get; set; }
        public decimal FineAmount { get; set; }
    }

    public class OnlinePaymentResponseDto
    {
        public int PaymentId { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public bool EmailSent { get; set; }
        public bool SmsSent { get; set; }
    }

    public class ManualPaymentDto
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public string FeeType { get; set; } = string.Empty;
        
        [Required]
        public string PaymentFrequency { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, 999999)]
        public decimal Amount { get; set; }
        
        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
        
        public string? ChequeNumber { get; set; }
        public string? ChequeDate { get; set; }
        public string? BankName { get; set; }
        
        public int? PaymentMonth { get; set; }
        public int? PaymentYear { get; set; }
        
        public string? Notes { get; set; }
    }
}