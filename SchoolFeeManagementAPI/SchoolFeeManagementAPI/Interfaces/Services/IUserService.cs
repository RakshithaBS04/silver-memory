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
        Task<ApiResponseDto<object>> GetMainUsersDataAsync();
        Task<ApiResponseDto<string>> TestNotificationsAsync();
        Task<ApiResponseDto<string>> LinkParentToStudentAsync(int parentUserId, string studentId);
        Task<ApiResponseDto<string>> CheckParentStudentLinksAsync();
        Task<ApiResponseDto<string>> FixParentStudentLinksAsync();
    }
}