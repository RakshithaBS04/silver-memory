using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IClassSectionService
    {
        Task<ApiResponseDto<string>> CreateClassSectionAsync(CreateClassSectionDto request);
        Task<ApiResponseDto<string>> UpdateClassSectionAsync(int id, CreateClassSectionDto request);
        Task<ApiResponseDto<IEnumerable<ClassSectionDto>>> GetClassSectionsAsync();
        Task<ApiResponseDto<ClassSectionDto>> GetClassSectionByIdAsync(int id);
        Task<ApiResponseDto<IEnumerable<ClassSectionDto>>> GetClassSectionsByClassAsync(int classNum);
        Task<ApiResponseDto<string>> DeleteClassSectionAsync(int id);
        Task<ApiResponseDto<string>> UpdateStudentCountAsync(int classSectionId);
        Task<ApiResponseDto<object>> GetMainClassSectionDataAsync();
    }
}