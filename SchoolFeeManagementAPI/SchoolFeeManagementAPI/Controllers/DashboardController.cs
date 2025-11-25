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
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<AdminDashboardDto>>> GetAdminDashboard()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _dashboardService.GetAdminDashboardAsync();
            return Ok(result);
        }

        [HttpGet("parent")]
        [Authorize(Roles = "Parent")]
        public async Task<ActionResult<ApiResponseDto<ParentDashboardDto>>> GetParentDashboard()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _dashboardService.GetParentDashboardAsync(userId);
            return Ok(result);
        }

        [HttpGet("staff")]
        [Authorize(Roles = "Staff")]
        public async Task<ActionResult<ApiResponseDto<StaffDashboardDto>>> GetStaffDashboard()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _dashboardService.GetStaffDashboardAsync(userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("consolidated")]
        public async Task<ActionResult<ApiResponseDto<ConsolidatedDashboardDto>>> GetConsolidatedDashboard()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _dashboardService.GetConsolidatedDashboardAsync(userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("recent-activities")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetRecentActivities()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = new ApiResponseDto<object>
            {
                Success = true,
                Message = "Recent activities retrieved successfully",
                Data = new List<object>()
            };
            return Ok(result);
        }
    }
}