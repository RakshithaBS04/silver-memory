using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Payment
{
    public class PaymentResponseDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentIdDisplay { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string FeeType { get; set; } = string.Empty;
        public string FeeTypeName { get; set; } = string.Empty;
        public string PaymentFrequency { get; set; } = string.Empty;
        public string PaymentFrequencyName { get; set; } = string.Empty;
        public decimal BaseAmount { get; set; }
        public decimal FineAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Balance { get; set; }
        public string Status { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string? PaymentMethod { get; set; }
        public string? PaymentMethodName { get; set; }
        public string? TransactionId { get; set; }
        public string? ReceiptNumber { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public int? PaymentMonth { get; set; }
        public int? PaymentYear { get; set; }
        public string? MonthYearDisplay { get; set; }
        public string? Notes { get; set; }
        public bool HasReceipt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PaymentHistoryDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public List<PaymentResponseDto> Payments { get; set; } = new();
        public decimal TotalPaid { get; set; }
        public decimal TotalPending { get; set; }
        public decimal TotalFine { get; set; }
    }

    public class PaymentReceiptDto
    {
        public string ReceiptNumber { get; set; } = string.Empty;
        public byte[] PdfData { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
    }
}