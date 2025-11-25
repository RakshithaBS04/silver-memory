using SchoolFeeManagementAPI.DTOs.Student;
using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IStudentService
    {
        Task<ApiResponseDto<string>> RegisterStudentAsync(StudentRegistrationDto request);
        Task<ApiResponseDto<string>> ApproveStudentAsync(StudentApprovalDto request);
        Task<ApiResponseDto<IEnumerable<StudentDto>>> GetStudentsAsync(int userId, string userRole);
        Task<ApiResponseDto<IEnumerable<StudentDto>>> GetPendingApprovalsAsync();
        Task<ApiResponseDto<StudentDto>> GetStudentByIdAsync(int id);
        Task<ApiResponseDto<IEnumerable<StudentDto>>> GetStudentsByParentAsync(int parentUserId);
        Task<ApiResponseDto<IEnumerable<StudentDto>>> GetStudentsByClassSectionAsync(int classSectionId);
        Task<ApiResponseDto<string>> LinkParentToStudentAsync(string studentId, int parentUserId);
        Task<ApiResponseDto<object>> GetConsolidatedStudentDataAsync(int userId, string userRole);
    }
}