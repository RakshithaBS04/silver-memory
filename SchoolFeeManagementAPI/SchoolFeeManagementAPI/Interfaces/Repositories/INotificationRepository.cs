using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetByRecipientUserIdAsync(int userId);
        Task<IEnumerable<Notification>> GetByTypeAsync(NotificationType type);
        Task<IEnumerable<Notification>> GetPendingNotificationsAsync();
        Task<IEnumerable<Notification>> GetScheduledNotificationsAsync();
        Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task MarkAsReadAsync(int notificationId);
        Task MarkAllAsReadAsync(int userId);
    }
}