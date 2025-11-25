using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.DTOs.Payment;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<ApiResponseDto<IEnumerable<PaymentResponseDto>>> GetOverduePaymentsAsync();
        Task<ApiResponseDto<string>> SendPaymentRemindersAsync();
        Task<ApiResponseDto<FeeSelectionDto>> GetFeeOptionsAsync(int studentId);
        Task<ApiResponseDto<OnlinePaymentResponseDto>> InitiateOnlinePaymentAsync(OnlinePaymentDto request, int userId);
        Task<ApiResponseDto<PaymentResponseDto>> RecordManualPaymentAsync(ManualPaymentDto request, int userId);
        Task<ApiResponseDto<PaymentHistoryDto>> GetPaymentHistoryAsync(int studentId);
        Task<ApiResponseDto<IEnumerable<PaymentResponseDto>>> GetAllPaymentsAsync(int? studentId, string? status, string? search, int? month, int? year);
        Task<ApiResponseDto<PaymentReceiptDto>> GetReceiptAsync(int paymentId);
        Task<ApiResponseDto<object>> GetPaymentStatisticsAsync(int? classId, int? month, int? year);
        Task<ApiResponseDto<string>> UpdatePaymentStatusAsync(int paymentId, object paymentData);
        Task<decimal> CalculateFineAsync(DateTime dueDate);
        Task<string> GenerateReceiptNumberAsync();
        Task<ApiResponseDto<string>> CreatePaymentsForStudentAsync(int studentId);
        Task<ApiResponseDto<object>> GetMainPaymentDataAsync(int userId, string userRole);
        Task<ApiResponseDto<object>> GetPaymentPortalDataAsync(int userId);
        Task<ApiResponseDto<object>> GetPaymentManagementDataAsync(int userId, string userRole);
        Task<ApiResponseDto<BulkPaymentResultDto>> ProcessBulkPaymentAsync(BulkPaymentDto request, int userId);
        Task<ApiResponseDto<byte[]>> ExportPaymentsAsync(int? classId, int? month, int? year);
    }
}