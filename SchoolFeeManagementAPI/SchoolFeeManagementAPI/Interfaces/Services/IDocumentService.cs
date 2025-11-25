using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IDocumentService
    {
        Task<ApiResponseDto<string>> UploadDocumentAsync(UploadDocumentDto request, int userId);
        Task<ApiResponseDto<IEnumerable<DocumentDto>>> GetDocumentsAsync();
        Task<ApiResponseDto<DocumentDto>> GetDocumentByIdAsync(int documentId);
        Task<ApiResponseDto<byte[]>> DownloadDocumentAsync(int documentId, int userId);
        Task<ApiResponseDto<string>> DeleteDocumentAsync(int documentId, int userId);
        Task<ApiResponseDto<IEnumerable<DocumentDto>>> GetDocumentsByStudentAsync(int studentId);
        Task<ApiResponseDto<object>> GetParentDocumentsAsync(int userId);
    }
}