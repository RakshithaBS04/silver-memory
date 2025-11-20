using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.DTOs.Payment
{
    public class CreatePaymentDto
    {
        [Required]
        public int StudentId { get; set; }
        
        public DateTime DueDate { get; set; }
        
        public string? Notes { get; set; }
        
        public bool IsFullPayment { get; set; } = false;
    }
}