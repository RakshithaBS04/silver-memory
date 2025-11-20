using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface INotificationService
    {
        Task<ApiResponseDto<string>> CreateNotificationAsync(CreateNotificationDto request);
        Task<ApiResponseDto<string>> SendBulkNotificationAsync(BulkNotificationDto request);
        Task<ApiResponseDto<IEnumerable<NotificationDto>>> GetNotificationsAsync(int userId);
        Task<ApiResponseDto<IEnumerable<NotificationDto>>> GetUnreadNotificationsAsync(int userId);
        Task<ApiResponseDto<int>> GetUnreadCountAsync(int userId);
        Task<ApiResponseDto<string>> MarkAsReadAsync(int notificationId, int userId);
        Task<ApiResponseDto<string>> MarkAllAsReadAsync(int userId);
        Task ProcessScheduledNotificationsAsync();
        Task SendPaymentReminderAsync(int studentId);
        Task SendPaymentConfirmationAsync(int paymentId);
        Task<ApiResponseDto<string>> SendPaymentConfirmationAsync(PaymentConfirmationDto request);
        Task<ApiResponseDto<string>> SendGeneralAnnouncementAsync(GeneralAnnouncementDto request);
    }
}