using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public enum AuditAction
    {
        Create = 1,
        Update = 2,
        Delete = 3,
        Login = 4,
        Logout = 5,
        Approve = 6,
        Reject = 7,
        Payment = 8
    }

    public class AuditLog
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        
        [Required]
        public AuditAction Action { get; set; }
        
        [Required]
        [StringLength(100)]
        public string EntityType { get; set; } = string.Empty;
        
        public int? EntityId { get; set; }
        
        [StringLength(1000)]
        public string? Details { get; set; }
        
        [StringLength(45)]
        public string? IpAddress { get; set; }
        
        [StringLength(500)]
        public string? UserAgent { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}