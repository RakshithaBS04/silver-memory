using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Student
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public int ClassSectionId { get; set; }
        public int Class { get; set; }
        public string Section { get; set; } = string.Empty;
        public bool UsesBusService { get; set; }
        public double? DistanceFromSchool { get; set; }
        public string ParentName { get; set; } = string.Empty;
        public string ParentContact { get; set; } = string.Empty;
        public string? ParentEmail { get; set; }
        public DateTime AdmissionDate { get; set; }
        public StudentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? ParentUserId { get; set; }
    }
}