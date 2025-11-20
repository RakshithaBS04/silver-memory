using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Data;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(SchoolFeeDbContext context) : base(context) { }

        public override async Task<User?> GetByIdAsync(int id)
        {
            return await _dbSet.Include(u => u.ClassSection)
                              .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.Include(u => u.ClassSection)
                              .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role)
        {
            return await _dbSet.Include(u => u.ClassSection)
                              .Where(u => u.Role == role)
                              .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetPendingApprovalsAsync()
        {
            return await _dbSet.Include(u => u.ClassSection)
                              .Where(u => !u.IsApproved && u.Role != UserRole.Admin)
                              .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetStaffByClassSectionAsync(int classSectionId)
        {
            return await _dbSet.Where(u => u.ClassSectionId == classSectionId && u.Role == UserRole.Staff)
                              .ToListAsync();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }
    }
}