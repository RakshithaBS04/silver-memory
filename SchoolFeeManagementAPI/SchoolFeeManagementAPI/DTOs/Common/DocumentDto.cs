using System.ComponentModel.DataAnnotations;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.DTOs.Common
{
    public class DocumentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DocumentType DocumentType { get; set; }
        public string? Description { get; set; }
        public long FileSize { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public int? StudentId { get; set; }
        public string? StudentName { get; set; }
        public string UploadedByUser { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class UploadDocumentDto
    {
        [Required]
        public IFormFile File { get; set; } = null!;

        [Required]
        public DocumentType DocumentType { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public int? StudentId { get; set; }
    }

    public class DocumentFilterDto : PaginationRequestDto
    {
        public DocumentType? DocumentType { get; set; }
        public int? StudentId { get; set; }
        public int? UploadedByUserId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}