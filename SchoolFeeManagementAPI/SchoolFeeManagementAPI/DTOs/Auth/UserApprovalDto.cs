using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.DTOs.Auth
{
    public class UserApprovalDto
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public bool IsApproved { get; set; }
        
        public string? Notes { get; set; }
    }
}