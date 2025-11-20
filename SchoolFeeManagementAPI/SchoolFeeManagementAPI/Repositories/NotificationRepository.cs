using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(SchoolFeeDbContext context) : base(context) { }

        public async Task<IEnumerable<Notification>> GetByRecipientUserIdAsync(int userId)
        {
            return await _dbSet.Include(n => n.RecipientUser)
                              .Include(n => n.Student)
                              .Where(n => n.RecipientUserId == userId)
                              .OrderByDescending(n => n.CreatedAt)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByTypeAsync(NotificationType type)
        {
            return await _dbSet.Include(n => n.RecipientUser)
                              .Include(n => n.Student)
                              .Where(n => n.Type == type)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetPendingNotificationsAsync()
        {
            return await _dbSet.Include(n => n.RecipientUser)
                              .Include(n => n.Student)
                              .Where(n => (n.SendEmail && n.EmailStatus == NotificationStatus.Pending) ||
                                         (n.SendSms && n.SmsStatus == NotificationStatus.Pending))
                              .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetScheduledNotificationsAsync()
        {
            return await _dbSet.Include(n => n.RecipientUser)
                              .Include(n => n.Student)
                              .Where(n => n.ScheduledFor.HasValue && n.ScheduledFor <= DateTime.UtcNow &&
                                         ((n.SendEmail && n.EmailStatus == NotificationStatus.Pending) ||
                                          (n.SendSms && n.SmsStatus == NotificationStatus.Pending)))
                              .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int userId)
        {
            return await _dbSet.Include(n => n.RecipientUser)
                              .Include(n => n.Student)
                              .Where(n => n.RecipientUserId == userId && !n.IsRead)
                              .OrderByDescending(n => n.CreatedAt)
                              .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _dbSet.CountAsync(n => n.RecipientUserId == userId && !n.IsRead);
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _dbSet.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            var notifications = await _dbSet.Where(n => n.RecipientUserId == userId && !n.IsRead).ToListAsync();
            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
        }
    }
}