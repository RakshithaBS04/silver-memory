using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public interface IAuditService
    {
        Task LogAsync(int userId, AuditAction action, string entityType, int? entityId = null, string? details = null, string? ipAddress = null, string? userAgent = null);
    }

    public class AuditService : IAuditService
    {
        private readonly SchoolFeeDbContext _context;

        public AuditService(SchoolFeeDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(int userId, AuditAction action, string entityType, int? entityId = null, string? details = null, string? ipAddress = null, string? userAgent = null)
        {
            var auditLog = new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Details = details,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                CreatedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }
    }
}