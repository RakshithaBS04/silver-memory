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
    public class ClassSectionController : ControllerBase
    {
        private readonly IClassSectionService _classSectionService;

        public ClassSectionController(IClassSectionService classSectionService)
        {
            _classSectionService = classSectionService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> CreateClassSection([FromForm] CreateClassSectionDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _classSectionService.CreateClassSectionAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> UpdateClassSection([Range(1, int.MaxValue)] int id, [FromForm] CreateClassSectionDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _classSectionService.UpdateClassSectionAsync(id, request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<ClassSectionDto>>>> GetClassSections()
        {
            var result = await _classSectionService.GetClassSectionsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponseDto<ClassSectionDto>>> GetClassSection([Range(1, int.MaxValue)] int id)
        {
            var result = await _classSectionService.GetClassSectionByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("by-class/{classNum}")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<ClassSectionDto>>>> GetClassSectionsByClass([Range(1, 12)] int classNum)
        {
            var result = await _classSectionService.GetClassSectionsByClassAsync(classNum);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> DeleteClassSection([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _classSectionService.DeleteClassSectionAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}/update-student-count")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> UpdateStudentCount([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _classSectionService.UpdateStudentCountAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("main-class-section")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetMainClassSectionData()
        {
            var result = await _classSectionService.GetMainClassSectionDataAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}