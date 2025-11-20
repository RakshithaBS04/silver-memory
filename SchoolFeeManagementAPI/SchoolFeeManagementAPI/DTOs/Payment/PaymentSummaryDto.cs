namespace SchoolFeeManagementAPI.DTOs.Payment
{
    public class PaymentSummaryDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentId_Display { get; set; } = string.Empty;
        public decimal TotalFeeAmount { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public int PendingPayments { get; set; }
        public int OverduePayments { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public DateTime? NextDueDate { get; set; }
    }

    public class FeeBreakdownDto
    {
        public decimal TuitionFee { get; set; }
        public decimal LibraryFee { get; set; }
        public decimal BusFee { get; set; }
        public decimal TotalFee { get; set; }
        public string BusFeeCategory { get; set; } = string.Empty;
    }
}