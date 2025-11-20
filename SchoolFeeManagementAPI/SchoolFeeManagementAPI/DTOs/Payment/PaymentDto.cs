using System.ComponentModel.DataAnnotations;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Payment
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentId_Display { get; set; } = string.Empty;
        public decimal TuitionFee { get; set; }
        public decimal LibraryFee { get; set; }
        public decimal BusFee { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Balance { get; set; }
        public PaymentStatus Status { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public string? TransactionId { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public string? ReceiptPath { get; set; }
    }



    public class ProcessPaymentDto
    {
        [Required]
        public int PaymentId { get; set; }
        
        [Required]
        [Range(0.01, 999999)]
        public decimal AmountPaid { get; set; }
        
        [Required]
        public PaymentMethod PaymentMethod { get; set; }
        
        public string? TransactionId { get; set; }
        public string? Notes { get; set; }
    }
}