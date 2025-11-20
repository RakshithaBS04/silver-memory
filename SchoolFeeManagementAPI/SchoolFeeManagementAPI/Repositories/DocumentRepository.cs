using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class DocumentRepository : GenericRepository<Document>, IDocumentRepository
    {
        public DocumentRepository(SchoolFeeDbContext context) : base(context) { }

        public new async Task<IEnumerable<Document>> GetAllAsync()
        {
            return await _dbSet.Include(d => d.Student)
                              .Include(d => d.UploadedByUser)
                              .OrderByDescending(d => d.CreatedAt)
                              .ToListAsync();
        }

        public new async Task<Document?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(d => d.Student)
                              .Include(d => d.UploadedByUser)
                              .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Document>> GetByStudentIdAsync(int studentId)
        {
            return await _dbSet.Include(d => d.Student)
                              .Include(d => d.UploadedByUser)
                              .Where(d => d.StudentId == studentId)
                              .OrderByDescending(d => d.CreatedAt)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByDocumentTypeAsync(DocumentType documentType)
        {
            return await _dbSet.Include(d => d.Student)
                              .Include(d => d.UploadedByUser)
                              .Where(d => d.DocumentType == documentType)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByUploadedUserIdAsync(int userId)
        {
            return await _dbSet.Include(d => d.Student)
                              .Include(d => d.UploadedByUser)
                              .Where(d => d.UploadedByUserId == userId)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            return await _dbSet.Include(d => d.Student)
                              .Include(d => d.UploadedByUser)
                              .Where(d => d.CreatedAt >= fromDate && d.CreatedAt <= toDate)
                              .ToListAsync();
        }
    }
}