using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status);
        Task<IEnumerable<Payment>> GetOverduePaymentsAsync();
        Task<IEnumerable<Payment>> GetPendingPaymentsAsync();
        Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<decimal> GetTotalCollectedAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<decimal> GetPendingAmountAsync();
        Task<Payment?> GetLatestPaymentByStudentAsync(int studentId);
        Task<Payment?> GetByStudentAndMonthAsync(int studentId, int month, int year, int feeStructureId);
        Task<IEnumerable<Payment>> GetByClassAndTypeAsync(int classSectionId, string feeType);
    }
}