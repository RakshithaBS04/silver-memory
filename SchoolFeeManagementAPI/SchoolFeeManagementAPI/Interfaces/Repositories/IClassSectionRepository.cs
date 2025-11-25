using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface IClassSectionRepository : IGenericRepository<ClassSection>
    {
        Task<ClassSection?> GetByClassAndSectionAsync(int classNum, string section);
        Task<IEnumerable<ClassSection>> GetByClassAsync(int classNum);
        Task<bool> ClassSectionExistsAsync(int classNum, string section);
        Task UpdateStudentCountAsync(int classSectionId);
        Task<IEnumerable<ClassSection>> GetAllWithStaffAsync();
    }
}