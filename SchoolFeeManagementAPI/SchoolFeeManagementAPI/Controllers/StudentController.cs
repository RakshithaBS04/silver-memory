using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolFeeManagementAPI.DTOs.Student;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Services;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.RateLimiting;

public class LinkParentDto
{
    [Required]
    public string StudentId { get; set; } = string.Empty;
    
    [Required]
    public int ParentUserId { get; set; }
}

namespace SchoolFeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        [EnableRateLimiting("StudentRegPolicy")]
        public async Task<ActionResult<ApiResponseDto<string>>> RegisterStudent([FromForm] StudentRegistrationDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _studentService.RegisterStudentAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> ApproveStudent([FromForm] StudentApprovalDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _studentService.ApproveStudentAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<StudentDto>>>> GetStudents()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(userRole))
                return Unauthorized("Invalid role");
            
            var result = await _studentService.GetStudentsAsync(userId, userRole);
            return Ok(result);
        }

        [HttpGet("pending-approvals")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<StudentDto>>>> GetPendingApprovals()
        {
            var result = await _studentService.GetPendingApprovalsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<StudentDto>>> GetStudent([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _studentService.GetStudentByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("by-parent")]
        [Authorize(Roles = "Parent")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<StudentDto>>>> GetStudentsByParent()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _studentService.GetStudentsByParentAsync(userId);
            return Ok(result);
        }

        [HttpGet("by-class-section/{classSectionId}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<StudentDto>>>> GetStudentsByClassSection([Range(1, int.MaxValue)] int classSectionId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _studentService.GetStudentsByClassSectionAsync(classSectionId);
            return Ok(result);
        }

        [HttpPost("link-parent")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> LinkParentToStudent([FromForm] LinkParentDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _studentService.LinkParentToStudentAsync(request.StudentId, request.ParentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("consolidated")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetConsolidatedStudentData()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(userRole))
                return Unauthorized("Invalid role");
            
            var result = await _studentService.GetConsolidatedStudentDataAsync(userId, userRole);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}