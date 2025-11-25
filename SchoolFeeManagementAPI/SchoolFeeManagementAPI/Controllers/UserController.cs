using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolFeeManagementAPI.DTOs.Auth;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Services;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<UserDto>>>> GetUsers()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.GetUsersAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> GetUser([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.GetUserByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("profile")]
        public async Task<ActionResult<ApiResponseDto<UserDto>>> GetProfile()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.GetUserProfileAsync(userId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("by-role/{role}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<UserDto>>>> GetUsersByRole([Required] string role)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (string.IsNullOrWhiteSpace(role))
                return BadRequest("Role is required");
            
            var result = await _userService.GetUsersByRoleAsync(role);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("staff/by-class-section/{classSectionId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<UserDto>>>> GetStaffByClassSection([Range(1, int.MaxValue)] int classSectionId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.GetStaffByClassSectionAsync(classSectionId);
            return Ok(result);
        }

        [HttpPut("profile")]
        public async Task<ActionResult<ApiResponseDto<string>>> UpdateProfile([FromForm] UpdateProfileDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _userService.UpdateUserProfileAsync(userId, request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}/assign-class")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> AssignClassToStaff([Range(1, int.MaxValue)] int id, [FromForm] AssignClassDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _userService.AssignClassToStaffAsync(id, request.ClassSectionId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> DeleteUser([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.DeleteUserAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> ApproveUser([FromForm] UserApprovalDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _userService.ApproveUserAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("pending-approvals")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<PendingUserDto>>>> GetPendingApprovals()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.GetPendingApprovalsAsync();
            return Ok(result);
        }

        [HttpGet("main-users")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetMainUsersData()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.GetMainUsersDataAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("test-notifications")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> TestNotifications()
        {
            var result = await _userService.TestNotificationsAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{parentUserId}/link-student/{studentId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> LinkParentToStudent([Range(1, int.MaxValue)] int parentUserId, [Required] string studentId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (string.IsNullOrWhiteSpace(studentId))
                return BadRequest("Student ID is required");
            
            var result = await _userService.LinkParentToStudentAsync(parentUserId, studentId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("check-parent-student-links")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> CheckParentStudentLinks()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.CheckParentStudentLinksAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("fix-parent-student-links")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> FixParentStudentLinks()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _userService.FixParentStudentLinksAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}