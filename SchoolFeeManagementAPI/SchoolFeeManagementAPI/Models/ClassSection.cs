using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public class ClassSection
    {
        public int Id { get; set; }
        
        [Required]
        [Range(1, 12, ErrorMessage = "Class must be between 1 and 12")]
        public int Class { get; set; }
        
        [Required]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;
        
        public int TotalStudents { get; set; } = 0;
        
        // Navigation properties
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<User> Staff { get; set; } = new List<User>();
        public ICollection<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();
    }
}