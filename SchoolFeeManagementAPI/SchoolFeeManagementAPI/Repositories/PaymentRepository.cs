using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(SchoolFeeDbContext context) : base(context) { }

        public new async Task<Payment?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(p => p.Student)
                              .ThenInclude(s => s.ClassSection)
                              .FirstOrDefaultAsync(p => p.Id == id);
        }

        public new async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _dbSet.Include(p => p.Student)
                              .ThenInclude(s => s.ClassSection)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetByStudentIdAsync(int studentId)
        {
            return await _dbSet.Include(p => p.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Where(p => p.StudentId == studentId)
                              .OrderByDescending(p => p.CreatedAt)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status)
        {
            return await _dbSet.Include(p => p.Student)
                              .Where(p => p.Status == status)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetOverduePaymentsAsync()
        {
            return await _dbSet.Include(p => p.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Where(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.UtcNow)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPendingPaymentsAsync()
        {
            return await _dbSet.Include(p => p.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Where(p => p.Status == PaymentStatus.Pending)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            return await _dbSet.Include(p => p.Student)
                              .Where(p => p.CreatedAt >= fromDate && p.CreatedAt <= toDate)
                              .ToListAsync();
        }

        public async Task<decimal> GetTotalCollectedAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _dbSet.Where(p => p.Status == PaymentStatus.Paid);
            
            if (fromDate.HasValue)
                query = query.Where(p => p.PaidDate >= fromDate);
            
            if (toDate.HasValue)
                query = query.Where(p => p.PaidDate <= toDate);

            return await query.SumAsync(p => p.AmountPaid);
        }

        public async Task<decimal> GetPendingAmountAsync()
        {
            return await _dbSet.Where(p => p.Status == PaymentStatus.Pending)
                              .SumAsync(p => p.Balance);
        }

        public async Task<Payment?> GetLatestPaymentByStudentAsync(int studentId)
        {
            return await _dbSet.Include(p => p.Student)
                              .Where(p => p.StudentId == studentId)
                              .OrderByDescending(p => p.CreatedAt)
                              .FirstOrDefaultAsync();
        }

        public async Task<Payment?> GetByStudentAndMonthAsync(int studentId, int month, int year, int feeStructureId)
        {
            return await _dbSet.FirstOrDefaultAsync(p => 
                p.StudentId == studentId && 
                p.Month == month && 
                p.Year == year && 
                p.FeeStructureId == feeStructureId);
        }

        public async Task<IEnumerable<Payment>> GetByClassAndTypeAsync(int classSectionId, string feeType)
        {
            return await _dbSet.Include(p => p.Student)
                              .Include(p => p.FeeStructure)
                              .Where(p => p.Student.ClassSectionId == classSectionId && 
                                         p.FeeStructure != null && p.FeeStructure.FeeType == feeType)
                              .ToListAsync();
        }
    }
}