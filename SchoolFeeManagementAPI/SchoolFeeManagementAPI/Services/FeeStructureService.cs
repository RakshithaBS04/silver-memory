using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class FeeStructureService : IFeeStructureService
    {
        private readonly IFeeStructureRepository _feeStructureRepository;
        private readonly IClassSectionRepository _classSectionRepository;
        private readonly IMapper _mapper;

        public FeeStructureService(IFeeStructureRepository feeStructureRepository,
                                 IClassSectionRepository classSectionRepository, IMapper mapper)
        {
            _feeStructureRepository = feeStructureRepository;
            _classSectionRepository = classSectionRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<string>> CreateFeeStructureAsync(CreateFeeStructureDto request)
        {
            var existingFeeStructure = await _feeStructureRepository.GetByClassSectionIdAsync(request.ClassSectionId);
            if (existingFeeStructure != null)
                return ApiResponseDto<string>.ErrorResponse("Fee structure already exists for this class section");

            var feeStructure = _mapper.Map<FeeStructure>(request);
            await _feeStructureRepository.AddAsync(feeStructure);

            return ApiResponseDto<string>.SuccessResponse("", "Fee structure created successfully");
        }

        public async Task<ApiResponseDto<string>> UpdateFeeStructureAsync(int id, CreateFeeStructureDto request)
        {
            var feeStructure = await _feeStructureRepository.GetByIdAsync(id);
            if (feeStructure == null)
                return ApiResponseDto<string>.ErrorResponse("Fee structure not found");

            // Only update fields that are provided (greater than 0)
            if (request.TuitionFee > 0)
                feeStructure.TuitionFee = request.TuitionFee;
            
            if (request.LibraryFee > 0)
                feeStructure.LibraryFee = request.LibraryFee;
            
            if (request.BusFeeUnder5Km > 0)
                feeStructure.BusFeeUnder5Km = request.BusFeeUnder5Km;
            
            if (request.BusFee5To10Km > 0)
                feeStructure.BusFee5To10Km = request.BusFee5To10Km;
            
            if (request.BusFee10To20Km > 0)
                feeStructure.BusFee10To20Km = request.BusFee10To20Km;
            
            if (request.BusFeeAbove20Km > 0)
                feeStructure.BusFeeAbove20Km = request.BusFeeAbove20Km;
            
            feeStructure.UpdatedAt = DateTime.Now;

            await _feeStructureRepository.UpdateAsync(feeStructure);
            return ApiResponseDto<string>.SuccessResponse("", "Fee structure updated successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<FeeStructureDto>>> GetFeeStructuresAsync()
        {
            var feeStructures = await _feeStructureRepository.GetAllAsync();
            var feeStructureDtos = _mapper.Map<List<FeeStructureDto>>(feeStructures);
            return ApiResponseDto<IEnumerable<FeeStructureDto>>.SuccessResponse(feeStructureDtos);
        }

        public async Task<ApiResponseDto<FeeStructureDto>> GetFeeStructureByClassSectionAsync(int classSectionId)
        {
            var feeStructure = await _feeStructureRepository.GetByClassSectionIdAsync(classSectionId);
            if (feeStructure == null)
                return ApiResponseDto<FeeStructureDto>.ErrorResponse("Fee structure not found");

            var feeStructureDto = _mapper.Map<FeeStructureDto>(feeStructure);
            return ApiResponseDto<FeeStructureDto>.SuccessResponse(feeStructureDto);
        }

        public async Task<ApiResponseDto<FeeStructureDto>> GetFeeStructureByStudentIdAsync(string studentId)
        {
            var feeStructure = await _feeStructureRepository.GetByStudentIdAsync(studentId);
            if (feeStructure == null)
                return ApiResponseDto<FeeStructureDto>.ErrorResponse("Fee structure not found for student");

            var feeStructureDto = _mapper.Map<FeeStructureDto>(feeStructure);
            return ApiResponseDto<FeeStructureDto>.SuccessResponse(feeStructureDto);
        }

        public async Task<ApiResponseDto<IEnumerable<ClassSectionDto>>> GetClassSectionsAsync()
        {
            var classSections = await _classSectionRepository.GetAllAsync();
            var classSectionDtos = _mapper.Map<List<ClassSectionDto>>(classSections);
            return ApiResponseDto<IEnumerable<ClassSectionDto>>.SuccessResponse(classSectionDtos);
        }
    }
}