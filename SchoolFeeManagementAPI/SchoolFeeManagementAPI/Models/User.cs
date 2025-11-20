using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public enum UserRole
    {
        Admin = 1,
        Staff = 2,
        Parent = 3
    }

    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required]
        public UserRole Role { get; set; }
        
        [Phone]
        public string? PhoneNumber { get; set; }
        
        public bool IsApproved { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // FK for staff specific
        public int? ClassSectionId { get; set; }
        public ClassSection? ClassSection { get; set; }
        
  
        public string? TempStudentId { get; set; } // Temporary storage during registration
        public ICollection<Student> Children { get; set; } = new List<Student>();
        
        public ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
    }
}