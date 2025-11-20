using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Models
{
    public enum DocumentType
    {
        Receipt = 1,
        AdmissionForm = 2,
        Notice = 3,
        Other = 4
    }

    public class Document
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;
        
        [Required]
        public DocumentType DocumentType { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [Range(1, 10485760, ErrorMessage = "File size must be between 1 byte and 10MB")]
        public long FileSize { get; set; }
        
        [StringLength(100)]
        public string ContentType { get; set; } = string.Empty;
        

        public int? StudentId { get; set; }
        public Student? Student { get; set; }
       
        [Required]
        public int UploadedByUserId { get; set; }
        public User UploadedByUser { get; set; } = null!;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}