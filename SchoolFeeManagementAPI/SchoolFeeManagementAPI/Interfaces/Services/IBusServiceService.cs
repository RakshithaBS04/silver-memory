using SchoolFeeManagementAPI.DTOs.BusService;
using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IBusServiceService
    {
        Task<ApiResponseDto<string>> CreateBusServiceRequestAsync(CreateBusServiceRequestDto request, int userId);
        Task<ApiResponseDto<string>> ProcessBusServiceRequestAsync(ProcessBusServiceRequestDto request, int adminUserId);
        Task<ApiResponseDto<IEnumerable<BusServiceRequestDto>>> GetBusServiceRequestsAsync();
        Task<ApiResponseDto<IEnumerable<BusServiceRequestDto>>> GetBusServiceRequestsByRoleAsync(int userId, string userRole);
        Task<ApiResponseDto<IEnumerable<BusServiceRequestDto>>> GetRequestsByStudentAsync(int studentId);
        Task<ApiResponseDto<IEnumerable<BusServiceRequestDto>>> GetPendingRequestsAsync();
    }
}