using System.ComponentModel.DataAnnotations;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Student
{
    public class StudentApprovalDto
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public StudentStatus Status { get; set; }
        
        public string? Notes { get; set; }
    }
}