using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface IFeeStructureRepository : IGenericRepository<FeeStructure>
    {
        Task<FeeStructure?> GetByClassSectionIdAsync(int classSectionId);
        Task<IEnumerable<FeeStructure>> GetByClassAsync(int classNum);
        Task<decimal> GetBusFeeByDistanceAsync(int classSectionId, double distance);
        Task<FeeStructure?> GetByStudentIdAsync(string studentId);
        Task<FeeStructure?> GetByClassAndTypeAsync(int classSectionId, string feeType);
    }
}