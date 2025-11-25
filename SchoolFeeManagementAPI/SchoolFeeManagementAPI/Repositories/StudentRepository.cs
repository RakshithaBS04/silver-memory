using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(SchoolFeeDbContext context) : base(context) { }

        public override async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _dbSet.Include(s => s.ClassSection)
                              .Where(s => s.Status == StudentStatus.Approved)
                              .ToListAsync();
        }

        public override async Task<Student?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(s => s.ClassSection)
                              .Include(s => s.ParentUser)
                              .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Student>> GetByClassSectionAsync(int classSectionId)
        {
            return await _dbSet.Include(s => s.ClassSection)
                              .Include(s => s.ParentUser)
                              .Where(s => s.ClassSectionId == classSectionId && s.Status == StudentStatus.Approved)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetByParentUserIdAsync(int parentUserId)
        {
            return await _dbSet.Include(s => s.ClassSection)
                              .Where(s => s.ParentUserId == parentUserId && s.Status == StudentStatus.Approved)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetPendingApprovalsAsync()
        {
            return await _dbSet.Include(s => s.ClassSection)
                              .Where(s => s.Status == StudentStatus.Pending)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Student>> GetByStatusAsync(StudentStatus status)
        {
            return await _dbSet.Include(s => s.ClassSection)
                              .Where(s => s.Status == status)
                              .ToListAsync();
        }

        public async Task<Student?> GetByStudentIdAsync(string studentId)
        {
            return await _dbSet.Include(s => s.ClassSection)
                              .Include(s => s.ParentUser)
                              .FirstOrDefaultAsync(s => s.StudentId == studentId);
        }

        public async Task<string> GenerateStudentIdAsync(int classId, string section)
        {
            var existingStudents = await _dbSet
                .Where(s => s.ClassSection.Class == classId && s.ClassSection.Section == section)
                .OrderBy(s => s.FirstName)
                .ThenBy(s => s.LastName)
                .ToListAsync();

            var serialNumber = existingStudents.Count + 1;
            return $"STU{classId:D2}{section}{serialNumber:D3}";
        }

        public async Task<bool> StudentIdExistsAsync(string studentId)
        {
            return await _dbSet.AnyAsync(s => s.StudentId == studentId);
        }

        public async Task<User?> GetParentUserAsync(int parentUserId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == parentUserId);
        }
    }
}