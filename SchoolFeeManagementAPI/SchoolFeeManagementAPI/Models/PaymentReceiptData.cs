namespace SchoolFeeManagementAPI.Models
{
    public class PaymentReceiptData
    {
        public string StudentName { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string ReceiptNumber { get; set; } = string.Empty;
        public string PaymentId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal TuitionFee { get; set; }
        public decimal LibraryFee { get; set; }
        public decimal BusFee { get; set; }
        public decimal LateFee { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime DueDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string FeeType { get; set; } = string.Empty;
        public string PaymentFrequency { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string SchoolAddress { get; set; } = string.Empty;
        public string SchoolPhone { get; set; } = string.Empty;
        public string SchoolEmail { get; set; } = string.Empty;
        public string SchoolWebsite { get; set; } = string.Empty;
        public string ParentName { get; set; } = string.Empty;
        public string ParentEmail { get; set; } = string.Empty;
        public string ParentPhone { get; set; } = string.Empty;
    }
}