using SchoolFeeManagementAPI.DTOs.Support;
using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface ISupportTicketService
    {
        Task<ApiResponseDto<string>> CreateTicketAsync(CreateSupportTicketDto request, int userId);
        Task<ApiResponseDto<string>> UpdateTicketAsync(UpdateSupportTicketDto request, int userId);
        Task<ApiResponseDto<IEnumerable<SupportTicketDto>>> GetTicketsAsync();
        Task<ApiResponseDto<IEnumerable<SupportTicketDto>>> GetTicketsByUserAsync(int userId);
        Task<ApiResponseDto<IEnumerable<SupportTicketDto>>> GetAssignedTicketsAsync(int staffUserId);
        Task<ApiResponseDto<SupportTicketDto>> GetTicketByIdAsync(int ticketId);
        Task<ApiResponseDto<IEnumerable<SupportTicketDto>>> GetOpenTicketsAsync();
        Task<ApiResponseDto<string>> NotifyTicketResolutionAsync(int ticketId);
    }
}