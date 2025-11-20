using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.DTOs.Common
{
    public class CreateClassSectionDto
    {
        [Required]
        [Range(1, 12, ErrorMessage = "Class must be between 1 and 12")]
        public int Class { get; set; }

        [Required]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;
    }
}