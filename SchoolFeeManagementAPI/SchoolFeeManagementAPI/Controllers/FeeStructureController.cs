using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Services;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FeeStructureController : ControllerBase
    {
        private readonly IFeeStructureService _feeStructureService;

        public FeeStructureController(IFeeStructureService feeStructureService)
        {
            _feeStructureService = feeStructureService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> CreateFeeStructure([FromForm] CreateFeeStructureDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _feeStructureService.CreateFeeStructureAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> UpdateFeeStructure([Range(1, int.MaxValue)] int id, [FromForm] CreateFeeStructureDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _feeStructureService.UpdateFeeStructureAsync(id, request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<FeeStructureDto>>>> GetFeeStructures()
        {
            var result = await _feeStructureService.GetFeeStructuresAsync();
            return Ok(result);
        }

        [HttpGet("by-class-section/{classSectionId}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<FeeStructureDto>>> GetFeeStructureByClassSection([Range(1, int.MaxValue)] int classSectionId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _feeStructureService.GetFeeStructureByClassSectionAsync(classSectionId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("by-student/{studentId}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<FeeStructureDto>>> GetFeeStructureByStudentId([Required] string studentId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (string.IsNullOrWhiteSpace(studentId))
                return BadRequest("Student ID is required");
            
            var result = await _feeStructureService.GetFeeStructureByStudentIdAsync(studentId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("class-sections")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<ClassSectionDto>>>> GetClassSections()
        {
            var result = await _feeStructureService.GetClassSectionsAsync();
            return Ok(result);
        }
    }
}