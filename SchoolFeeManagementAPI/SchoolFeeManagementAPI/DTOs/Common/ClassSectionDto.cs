using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.DTOs.Common
{
    public class ClassSectionDto
    {
        public int Id { get; set; }
        public int Class { get; set; }
        public string Section { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public string? ClassTeacher { get; set; }
    }

    public class FeeStructureDto
    {
        public int Id { get; set; }
        public int ClassSectionId { get; set; }
        public int Class { get; set; }
        public string Section { get; set; } = string.Empty;
        public decimal TuitionFee { get; set; }
        public decimal LibraryFee { get; set; }
        public decimal MonthlyTuitionFee { get; set; }
        public decimal MonthlyLibraryFee { get; set; }
        public decimal FullPaymentTuitionFee { get; set; }
        public decimal FullPaymentLibraryFee { get; set; }
        public decimal FullPaymentTotal { get; set; }
        public decimal TotalAnnualFee { get; set; }
        public decimal MonthlyTotal { get; set; }
        public decimal BusFeeUnder5Km { get; set; }
        public decimal BusFee5To10Km { get; set; }
        public decimal BusFee10To20Km { get; set; }
        public decimal BusFeeAbove20Km { get; set; }
    }

    public class CreateFeeStructureDto
    {
        [Required]
        public int ClassSectionId { get; set; }

        [Required]
        [Range(0, 999999)]
        public decimal TuitionFee { get; set; }

        [Required]
        [Range(0, 999999)]
        public decimal LibraryFee { get; set; }

        [Range(0, 999999)]
        public decimal BusFeeUnder5Km { get; set; } = 8000;

        [Range(0, 999999)]
        public decimal BusFee5To10Km { get; set; } = 15000;

        [Range(0, 999999)]
        public decimal BusFee10To20Km { get; set; } = 20000;

        [Range(0, 999999)]
        public decimal BusFeeAbove20Km { get; set; } = 30000;
    }
}