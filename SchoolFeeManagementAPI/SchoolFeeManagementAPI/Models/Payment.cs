using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public enum PaymentStatus
    {
        Pending = 1,
        Paid = 2,
        Overdue = 3,
        Cancelled = 4
    }

    public enum PaymentMethod
    {
        Online = 1,
        Cash = 2,
        Cheque = 3
    }

    

    public class Payment
    {
        public int Id { get; set; }
        
        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        
        [Required]
        [Range(0, 999999, ErrorMessage = "Tuition fee must be a positive amount")]
        public decimal TuitionFee { get; set; }
        
        [Required]
        [Range(0, 999999, ErrorMessage = "Library fee must be a positive amount")]
        public decimal LibraryFee { get; set; }
        
        [Range(0, 999999, ErrorMessage = "Bus fee must be a positive amount")]
        public decimal BusFee { get; set; } = 0;
        
        [Required]
        [Range(0, 999999, ErrorMessage = "Total amount must be a positive amount")]
        public decimal TotalAmount { get; set; }
        
        [Range(0, 999999, ErrorMessage = "Amount paid must be a positive amount")]
        public decimal AmountPaid { get; set; } = 0;
        
        public decimal Balance { get; set; }
        
        [Range(0, 999999, ErrorMessage = "Late fee must be a positive amount")]
        public decimal LateFee { get; set; } = 0;
        
        public int LateDays { get; set; } = 0;
        
        [Required]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        
        public PaymentMethod? PaymentMethod { get; set; }
        
        [StringLength(100)]
        public string? TransactionId { get; set; }
        
        [StringLength(50)]
        public string? ChequeNumber { get; set; }
        
        public DateTime? ChequeDate { get; set; }
        
        [StringLength(100)]
        public string? BankName { get; set; }
        
        [Required]
        public DateTime DueDate { get; set; }
        
        public DateTime? PaidDate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        [StringLength(500)]
        public string? ReceiptPath { get; set; }
        
        [StringLength(50)]
        public string? FeeType { get; set; }
        
        [StringLength(50)]
        public string? PaymentFrequency { get; set; }
        
        public int? Month { get; set; }
        public int? Year { get; set; }
        public int? PaymentMonth { get; set; }
        public int? PaymentYear { get; set; }
        public int? FeeStructureId { get; set; }
        public FeeStructure? FeeStructure { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}