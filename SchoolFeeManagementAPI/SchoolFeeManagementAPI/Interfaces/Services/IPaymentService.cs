using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.DTOs.Payment;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IPaymentService
    {
        // Legacy methods (keep for backward compatibility)
        Task<ApiResponseDto<string>> CreatePaymentAsync(CreatePaymentDto request);
        Task<ApiResponseDto<string>> ProcessPaymentAsync(ProcessPaymentDto request);
        Task<ApiResponseDto<IEnumerable<PaymentDto>>> GetPaymentsAsync();
        Task<ApiResponseDto<IEnumerable<PaymentDto>>> GetPaymentsByStudentAsync(int studentId);
        Task<ApiResponseDto<PaymentSummaryDto>> GetPaymentSummaryAsync(int studentId);
        Task<ApiResponseDto<FeeBreakdownDto>> GetFeeBreakdownAsync(int studentId);
        Task<ApiResponseDto<IEnumerable<PaymentResponseDto>>> GetOverduePaymentsAsync();
        Task<ApiResponseDto<byte[]>> GenerateReceiptAsync(int paymentId);
        Task<ApiResponseDto<string>> SendPaymentRemindersAsync();
        
        // New comprehensive payment methods
        Task<ApiResponseDto<FeeSelectionDto>> GetFeeOptionsAsync(int studentId);
        Task<ApiResponseDto<OnlinePaymentResponseDto>> InitiateOnlinePaymentAsync(OnlinePaymentDto request, int userId);
        Task<ApiResponseDto<PaymentResponseDto>> RecordManualPaymentAsync(ManualPaymentDto request, int userId);
        Task<ApiResponseDto<PaymentHistoryDto>> GetPaymentHistoryAsync(int studentId);
        Task<ApiResponseDto<IEnumerable<PaymentResponseDto>>> GetAllPaymentsAsync(int? studentId, string? status, string? feeType, int? month, int? year);
        Task<ApiResponseDto<PaymentReceiptDto>> GetReceiptAsync(int paymentId);
        Task<ApiResponseDto<object>> GetPaymentStatisticsAsync(int? classId, int? month, int? year);
        Task<ApiResponseDto<string>> UpdatePaymentStatusAsync(int paymentId, object paymentData);
        Task<decimal> CalculateFineAsync(DateTime dueDate);
        Task<string> GenerateReceiptNumberAsync();

        Task<ApiResponseDto<string>> TestNotificationsAsync();
        Task<ApiResponseDto<string>> CreatePaymentsForStudentAsync(int studentId);
    }
}