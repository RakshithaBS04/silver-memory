using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class BusServiceRequestRepository : GenericRepository<BusServiceRequest>, IBusServiceRequestRepository
    {
        public BusServiceRequestRepository(SchoolFeeDbContext context) : base(context) { }

        public new async Task<BusServiceRequest?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(bsr => bsr.Student)
                              .Include(bsr => bsr.ProcessedByUser)
                              .FirstOrDefaultAsync(bsr => bsr.Id == id);
        }

        public new async Task<IEnumerable<BusServiceRequest>> GetAllAsync()
        {
            return await _dbSet.Include(bsr => bsr.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Include(bsr => bsr.ProcessedByUser)
                              .ToListAsync();
        }

        public async Task<IEnumerable<BusServiceRequest>> GetByStudentIdAsync(int studentId)
        {
            return await _dbSet.Include(bsr => bsr.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Include(bsr => bsr.ProcessedByUser)
                              .Where(bsr => bsr.StudentId == studentId)
                              .OrderByDescending(bsr => bsr.RequestDate)
                              .ToListAsync();
        }

        public async Task<IEnumerable<BusServiceRequest>> GetByStatusAsync(BusServiceRequestStatus status)
        {
            return await _dbSet.Include(bsr => bsr.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Include(bsr => bsr.ProcessedByUser)
                              .Where(bsr => bsr.Status == status)
                              .ToListAsync();
        }

        public async Task<IEnumerable<BusServiceRequest>> GetPendingRequestsAsync()
        {
            return await GetByStatusAsync(BusServiceRequestStatus.Pending);
        }

        public async Task<BusServiceRequest?> GetLatestRequestByStudentAsync(int studentId)
        {
            return await _dbSet.Include(bsr => bsr.Student)
                              .Include(bsr => bsr.ProcessedByUser)
                              .Where(bsr => bsr.StudentId == studentId)
                              .OrderByDescending(bsr => bsr.RequestDate)
                              .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<BusServiceRequest>> GetByStaffClassAsync(int staffUserId)
        {
            return await _dbSet.Include(bsr => bsr.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Include(bsr => bsr.ProcessedByUser)
                              .Where(bsr => bsr.Student.ClassSection.Staff.Any(u => u.Id == staffUserId))
                              .OrderByDescending(bsr => bsr.RequestDate)
                              .ToListAsync();
        }

        public async Task<IEnumerable<BusServiceRequest>> GetByParentUserIdAsync(int parentUserId)
        {
            return await _dbSet.Include(bsr => bsr.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Include(bsr => bsr.ProcessedByUser)
                              .Where(bsr => bsr.Student.ParentUserId == parentUserId)
                              .OrderByDescending(bsr => bsr.RequestDate)
                              .ToListAsync();
        }
    }
}