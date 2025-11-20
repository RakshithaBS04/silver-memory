using SchoolFeeManagementAPI.DTOs.Auth;
using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IUserService
    {
        Task<ApiResponseDto<IEnumerable<UserDto>>> GetUsersAsync();
        Task<ApiResponseDto<UserDto>> GetUserByIdAsync(int id);
        Task<ApiResponseDto<UserDto>> GetUserProfileAsync(int userId);
        Task<ApiResponseDto<string>> UpdateUserProfileAsync(int userId, UpdateProfileDto request);
        Task<ApiResponseDto<IEnumerable<UserDto>>> GetUsersByRoleAsync(string role);
        Task<ApiResponseDto<IEnumerable<UserDto>>> GetStaffByClassSectionAsync(int classSectionId);
        Task<ApiResponseDto<string>> AssignClassToStaffAsync(int userId, int classSectionId);
        Task<ApiResponseDto<string>> DeleteUserAsync(int userId);
        Task<ApiResponseDto<string>> ApproveUserAsync(UserApprovalDto request);
        Task<ApiResponseDto<IEnumerable<PendingUserDto>>> GetPendingApprovalsAsync();
    }
}