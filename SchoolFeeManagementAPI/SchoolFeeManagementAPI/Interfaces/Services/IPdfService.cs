using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IPdfService
    {
        Task<byte[]> GeneratePaymentReceiptAsync(Payment payment);
        Task<byte[]> GeneratePaymentReceiptAsync(PaymentReceiptData receiptData);
        Task<byte[]> GenerateStudentReportAsync(Student student);
        Task<byte[]> GenerateFeeStructureReportAsync(List<FeeStructure> feeStructures);
        Task<string> SaveReceiptAsync(byte[] pdfBytes, string fileName);
    }
}