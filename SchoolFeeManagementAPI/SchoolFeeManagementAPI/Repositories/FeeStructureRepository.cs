using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class FeeStructureRepository : GenericRepository<FeeStructure>, IFeeStructureRepository
    {
        public FeeStructureRepository(SchoolFeeDbContext context) : base(context) { }

        public new async Task<IEnumerable<FeeStructure>> GetAllAsync()
        {
            return await _dbSet.Include(fs => fs.ClassSection)
                              .OrderBy(fs => fs.ClassSection.Class)
                              .ThenBy(fs => fs.ClassSection.Section)
                              .ToListAsync();
        }

        public new async Task<FeeStructure?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(fs => fs.ClassSection)
                              .FirstOrDefaultAsync(fs => fs.Id == id);
        }

        public async Task<FeeStructure?> GetByClassSectionIdAsync(int classSectionId)
        {
            return await _dbSet.Include(fs => fs.ClassSection)
                              .FirstOrDefaultAsync(fs => fs.ClassSectionId == classSectionId);
        }

        public async Task<IEnumerable<FeeStructure>> GetByClassAsync(int classNum)
        {
            return await _dbSet.Include(fs => fs.ClassSection)
                              .Where(fs => fs.ClassSection.Class == classNum)
                              .ToListAsync();
        }

        public async Task<decimal> GetBusFeeByDistanceAsync(int classSectionId, double distance)
        {
            var feeStructure = await GetByClassSectionIdAsync(classSectionId);
            if (feeStructure == null) return 0;

            return distance switch
            {
                < 5 => feeStructure.BusFeeUnder5Km,
                >= 5 and <= 10 => feeStructure.BusFee5To10Km,
                > 10 and <= 20 => feeStructure.BusFee10To20Km,
                > 20 => feeStructure.BusFeeAbove20Km,
                _ => 0
            };
        }

        public async Task<FeeStructure?> GetByStudentIdAsync(string studentId)
        {
            return await _dbSet.Include(fs => fs.ClassSection)
                              .Where(fs => fs.ClassSection.Students.Any(s => s.StudentId == studentId))
                              .FirstOrDefaultAsync();
        }

        public async Task<FeeStructure?> GetByClassAndTypeAsync(int classSectionId, string feeType)
        {
            return await _dbSet.Include(fs => fs.ClassSection)
                              .FirstOrDefaultAsync(fs => fs.ClassSectionId == classSectionId && fs.FeeType == feeType);
        }
    }
}