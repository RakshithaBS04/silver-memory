using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Interfaces.Repositories
{
    public interface ISupportTicketRepository : IGenericRepository<SupportTicket>
    {
        Task<IEnumerable<SupportTicket>> GetByCreatedUserIdAsync(int userId);
        Task<IEnumerable<SupportTicket>> GetByAssignedUserIdAsync(int userId);
        Task<IEnumerable<SupportTicket>> GetByStatusAsync(TicketStatus status);
        Task<IEnumerable<SupportTicket>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<SupportTicket>> GetOpenTicketsAsync();
        Task<IEnumerable<SupportTicket>> GetTicketsByClassSectionAsync(int classSectionId);
    }
}