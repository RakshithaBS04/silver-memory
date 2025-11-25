using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface IBusServiceRequestRepository : IGenericRepository<BusServiceRequest>
    {
        Task<IEnumerable<BusServiceRequest>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<BusServiceRequest>> GetByStatusAsync(BusServiceRequestStatus status);
        Task<IEnumerable<BusServiceRequest>> GetPendingRequestsAsync();
        Task<BusServiceRequest?> GetLatestRequestByStudentAsync(int studentId);
        Task<IEnumerable<BusServiceRequest>> GetByStaffClassAsync(int staffUserId);
        Task<IEnumerable<BusServiceRequest>> GetByParentUserIdAsync(int parentUserId);
    }
}