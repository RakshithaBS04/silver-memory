using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetByRoleAsync(UserRole role);
        Task<IEnumerable<User>> GetPendingApprovalsAsync();
        Task<IEnumerable<User>> GetStaffByClassSectionAsync(int classSectionId);
        Task<bool> EmailExistsAsync(string email);
    }
}