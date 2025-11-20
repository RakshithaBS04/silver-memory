using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface IDocumentRepository : IGenericRepository<Document>
    {
        Task<IEnumerable<Document>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Document>> GetByDocumentTypeAsync(DocumentType documentType);
        Task<IEnumerable<Document>> GetByUploadedUserIdAsync(int userId);
        Task<IEnumerable<Document>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
    }
}