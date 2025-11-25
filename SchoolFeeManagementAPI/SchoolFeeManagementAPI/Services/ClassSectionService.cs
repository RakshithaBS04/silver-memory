using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class ClassSectionService : IClassSectionService
    {
        private readonly IClassSectionRepository _classSectionRepository;
        private readonly IMapper _mapper;

        public ClassSectionService(IClassSectionRepository classSectionRepository, IMapper mapper)
        {
            _classSectionRepository = classSectionRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<string>> CreateClassSectionAsync(CreateClassSectionDto request)
        {
            var exists = await _classSectionRepository.ClassSectionExistsAsync(request.Class, request.Section);
            if (exists)
                return ApiResponseDto<string>.ErrorResponse("Class section already exists");

            var classSection = new ClassSection
            {
                Class = request.Class,
                Section = request.Section,
                TotalStudents = 0
            };

            await _classSectionRepository.AddAsync(classSection);
            return ApiResponseDto<string>.SuccessResponse("", "Class section created successfully");
        }

        public async Task<ApiResponseDto<string>> UpdateClassSectionAsync(int id, CreateClassSectionDto request)
        {
            var classSection = await _classSectionRepository.GetByIdAsync(id);
            if (classSection == null)
                return ApiResponseDto<string>.ErrorResponse("Class section not found");

            // Only update fields that are provided (not default values)
            if (request.Class > 0)
            {
                var exists = await _classSectionRepository.ClassSectionExistsAsync(request.Class, request.Section ?? classSection.Section);
                if (exists && classSection.Class != request.Class)
                    return ApiResponseDto<string>.ErrorResponse("Class section already exists");
                
                classSection.Class = request.Class;
            }
            
            if (!string.IsNullOrEmpty(request.Section))
            {
                var exists = await _classSectionRepository.ClassSectionExistsAsync(classSection.Class, request.Section);
                if (exists && classSection.Section != request.Section)
                    return ApiResponseDto<string>.ErrorResponse("Class section already exists");
                
                classSection.Section = request.Section;
            }

            await _classSectionRepository.UpdateAsync(classSection);
            return ApiResponseDto<string>.SuccessResponse("", "Class section updated successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<ClassSectionDto>>> GetClassSectionsAsync()
        {
            var classSections = await _classSectionRepository.GetAllWithStaffAsync();
            var classSectionDtos = _mapper.Map<List<ClassSectionDto>>(classSections);
            return ApiResponseDto<IEnumerable<ClassSectionDto>>.SuccessResponse(classSectionDtos);
        }

        public async Task<ApiResponseDto<ClassSectionDto>> GetClassSectionByIdAsync(int id)
        {
            var classSection = await _classSectionRepository.GetByIdAsync(id);
            if (classSection == null)
                return ApiResponseDto<ClassSectionDto>.ErrorResponse("Class section not found");

            var classSectionDto = _mapper.Map<ClassSectionDto>(classSection);
            return ApiResponseDto<ClassSectionDto>.SuccessResponse(classSectionDto);
        }

        public async Task<ApiResponseDto<IEnumerable<ClassSectionDto>>> GetClassSectionsByClassAsync(int classNum)
        {
            var classSections = await _classSectionRepository.GetByClassAsync(classNum);
            var classSectionDtos = _mapper.Map<List<ClassSectionDto>>(classSections);
            return ApiResponseDto<IEnumerable<ClassSectionDto>>.SuccessResponse(classSectionDtos);
        }

        public async Task<ApiResponseDto<string>> DeleteClassSectionAsync(int id)
        {
            var classSection = await _classSectionRepository.GetByIdAsync(id);
            if (classSection == null)
                return ApiResponseDto<string>.ErrorResponse("Class section not found");

            if (classSection.TotalStudents > 0)
                return ApiResponseDto<string>.ErrorResponse("Cannot delete class section with students");

            await _classSectionRepository.DeleteAsync(classSection);
            return ApiResponseDto<string>.SuccessResponse("", "Class section deleted successfully");
        }

        public async Task<ApiResponseDto<string>> UpdateStudentCountAsync(int classSectionId)
        {
            await _classSectionRepository.UpdateStudentCountAsync(classSectionId);
            return ApiResponseDto<string>.SuccessResponse("", "Student count updated successfully");
        }

        public async Task<ApiResponseDto<object>> GetMainClassSectionDataAsync()
        {
            try
            {
                var classSections = await _classSectionRepository.GetAllWithStaffAsync();
                var classSectionDtos = _mapper.Map<List<ClassSectionDto>>(classSections);
                
                var consolidatedData = new
                {
                    ClassSections = classSectionDtos
                };
                
                return ApiResponseDto<object>.SuccessResponse(consolidatedData);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<object>.ErrorResponse($"Error loading class section data: {ex.Message}");
            }
        }
    }
}