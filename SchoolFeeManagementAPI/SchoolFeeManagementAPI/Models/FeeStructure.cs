using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public class FeeStructure
    {
        public int Id { get; set; }
        
        [Required]
        public int ClassSectionId { get; set; }
        public ClassSection ClassSection { get; set; } = null!;
        
        [Required]
        [Range(0, 999999, ErrorMessage = "Tuition fee must be a positive amount")]
        public decimal TuitionFee { get; set; }
        
        [Required]
        [Range(0, 999999, ErrorMessage = "Library fee must be a positive amount")]
        public decimal LibraryFee { get; set; }
        
        // Monthly payment amounts 
        public decimal MonthlyTuitionFee => TuitionFee / 10;
        public decimal MonthlyLibraryFee => LibraryFee / 10;
        
        // Full payment with 5% discount
        public decimal FullPaymentTuitionFee => TuitionFee * 0.95m;
        public decimal FullPaymentLibraryFee => LibraryFee * 0.95m;
        public decimal FullPaymentTotal => FullPaymentTuitionFee + FullPaymentLibraryFee;
        
        // Total fees
        public decimal TotalAnnualFee => TuitionFee + LibraryFee;
        public decimal MonthlyTotal => MonthlyTuitionFee + MonthlyLibraryFee;
        
        // Bus fees based on distance
        public decimal BusFeeUnder5Km { get; set; } = 8000;
        public decimal BusFee5To10Km { get; set; } = 15000;
        public decimal BusFee10To20Km { get; set; } = 20000;
        public decimal BusFeeAbove20Km { get; set; } = 30000;
        
        // Additional properties for compatibility
        [StringLength(50)]
        public string FeeType { get; set; } = "Tuition";
        public decimal Amount => TotalAnnualFee;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}