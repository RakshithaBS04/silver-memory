using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IFeeStructureService
    {
        Task<ApiResponseDto<string>> CreateFeeStructureAsync(CreateFeeStructureDto request);
        Task<ApiResponseDto<string>> UpdateFeeStructureAsync(int id, CreateFeeStructureDto request);
        Task<ApiResponseDto<IEnumerable<FeeStructureDto>>> GetFeeStructuresAsync();
        Task<ApiResponseDto<FeeStructureDto>> GetFeeStructureByClassSectionAsync(int classSectionId);
        Task<ApiResponseDto<FeeStructureDto>> GetFeeStructureByStudentIdAsync(string studentId);
        Task<ApiResponseDto<IEnumerable<ClassSectionDto>>> GetClassSectionsAsync();
    }
}