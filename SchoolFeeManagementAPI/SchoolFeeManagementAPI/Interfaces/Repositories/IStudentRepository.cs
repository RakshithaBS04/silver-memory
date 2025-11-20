using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<IEnumerable<Student>> GetByClassSectionAsync(int classSectionId);
        Task<IEnumerable<Student>> GetByParentUserIdAsync(int parentUserId);
        Task<IEnumerable<Student>> GetPendingApprovalsAsync();
        Task<IEnumerable<Student>> GetByStatusAsync(StudentStatus status);
        Task<Student?> GetByStudentIdAsync(string studentId);
        Task<string> GenerateStudentIdAsync(int classId, string section);
        Task<bool> StudentIdExistsAsync(string studentId);
        Task<User?> GetParentUserAsync(int parentUserId);
    }
}