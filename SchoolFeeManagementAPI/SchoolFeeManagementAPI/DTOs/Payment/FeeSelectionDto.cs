using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Payment
{
    public class FeeSelectionDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public List<FeeOptionDto> AvailableFees { get; set; } = new();
        public decimal TotalPendingAmount { get; set; }
        public DateTime NextDueDate { get; set; }
    }

    public class FeeOptionDto
    {
        public string FeeType { get; set; } = string.Empty;
        public string FeeTypeName { get; set; } = string.Empty;
        public decimal MonthlyAmount { get; set; }
        public decimal FullYearAmount { get; set; }
        public bool AllowsMonthlyPayment { get; set; }
        public bool AllowsFullPayment { get; set; }
        public List<PendingMonthDto> PendingMonths { get; set; } = new();
    }

    public class PendingMonthDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal FineAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsOverdue { get; set; }
    }
}