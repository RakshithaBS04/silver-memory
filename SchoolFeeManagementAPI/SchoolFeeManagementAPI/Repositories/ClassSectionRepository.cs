using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class ClassSectionRepository : GenericRepository<ClassSection>, IClassSectionRepository
    {
        public ClassSectionRepository(SchoolFeeDbContext context) : base(context) { }

        public async Task<ClassSection?> GetByClassAndSectionAsync(int classNum, string section)
        {
            return await _dbSet.FirstOrDefaultAsync(cs => cs.Class == classNum && cs.Section == section);
        }

        public async Task<IEnumerable<ClassSection>> GetByClassAsync(int classNum)
        {
            return await _dbSet.Where(cs => cs.Class == classNum).ToListAsync();
        }

        public async Task<bool> ClassSectionExistsAsync(int classNum, string section)
        {
            return await _dbSet.AnyAsync(cs => cs.Class == classNum && cs.Section == section);
        }

        public async Task UpdateStudentCountAsync(int classSectionId)
        {
            var classSection = await _dbSet.FindAsync(classSectionId);
            if (classSection != null)
            {
                var studentCount = await _context.Students
                    .CountAsync(s => s.ClassSectionId == classSectionId && s.Status == StudentStatus.Approved);
                
                classSection.TotalStudents = studentCount;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ClassSection>> GetAllWithStaffAsync()
        {
            return await _dbSet.Include(cs => cs.Staff).ToListAsync();
        }
    }
}