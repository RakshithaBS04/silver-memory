using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<ApiResponseDto<AdminDashboardDto>> GetAdminDashboardAsync();
        Task<ApiResponseDto<ParentDashboardDto>> GetParentDashboardAsync(int parentUserId);
        Task<ApiResponseDto<StaffDashboardDto>> GetStaffDashboardAsync(int staffUserId);
        Task<ApiResponseDto<ConsolidatedDashboardDto>> GetConsolidatedDashboardAsync(int userId);
    }
}