using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class SupportTicketRepository : GenericRepository<SupportTicket>, ISupportTicketRepository
    {
        public SupportTicketRepository(SchoolFeeDbContext context) : base(context) { }

        public new async Task<IEnumerable<SupportTicket>> GetAllAsync()
        {
            return await _dbSet.Include(st => st.CreatedByUser)
                              .Include(st => st.Student)
                              .Include(st => st.AssignedToUser)
                              .OrderByDescending(st => st.CreatedAt)
                              .ToListAsync();
        }

        public new async Task<SupportTicket?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(st => st.CreatedByUser)
                              .Include(st => st.Student)
                              .Include(st => st.AssignedToUser)
                              .FirstOrDefaultAsync(st => st.Id == id);
        }

        public async Task<IEnumerable<SupportTicket>> GetByCreatedUserIdAsync(int userId)
        {
            return await _dbSet.Include(st => st.CreatedByUser)
                              .Include(st => st.Student)
                              .Include(st => st.AssignedToUser)
                              .Where(st => st.CreatedByUserId == userId)
                              .OrderByDescending(st => st.CreatedAt)
                              .ToListAsync();
        }

        public async Task<IEnumerable<SupportTicket>> GetByAssignedUserIdAsync(int userId)
        {
            return await _dbSet.Include(st => st.CreatedByUser)
                              .Include(st => st.Student)
                              .Include(st => st.AssignedToUser)
                              .Where(st => st.AssignedToUserId == userId)
                              .OrderByDescending(st => st.CreatedAt)
                              .ToListAsync();
        }

        public async Task<IEnumerable<SupportTicket>> GetByStatusAsync(TicketStatus status)
        {
            return await _dbSet.Include(st => st.CreatedByUser)
                              .Include(st => st.Student)
                              .Include(st => st.AssignedToUser)
                              .Where(st => st.Status == status)
                              .ToListAsync();
        }

        public async Task<IEnumerable<SupportTicket>> GetByStudentIdAsync(int studentId)
        {
            return await _dbSet.Include(st => st.CreatedByUser)
                              .Include(st => st.Student)
                              .Include(st => st.AssignedToUser)
                              .Where(st => st.StudentId == studentId)
                              .ToListAsync();
        }

        public async Task<IEnumerable<SupportTicket>> GetOpenTicketsAsync()
        {
            return await _dbSet.Include(st => st.CreatedByUser)
                              .Include(st => st.Student)
                              .Include(st => st.AssignedToUser)
                              .Where(st => st.Status == TicketStatus.Open || st.Status == TicketStatus.InProgress)
                              .ToListAsync();
        }

        public async Task<IEnumerable<SupportTicket>> GetTicketsByClassSectionAsync(int classSectionId)
        {
            return await _dbSet.Include(st => st.CreatedByUser)
                              .Include(st => st.Student)
                              .ThenInclude(s => s.ClassSection)
                              .Include(st => st.AssignedToUser)
                              .Where(st => st.Student != null && st.Student.ClassSectionId == classSectionId)
                              .ToListAsync();
        }
    }
}