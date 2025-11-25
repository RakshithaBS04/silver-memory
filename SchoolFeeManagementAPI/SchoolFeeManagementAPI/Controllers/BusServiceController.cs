using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolFeeManagementAPI.DTOs.BusService;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Services;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BusServiceController : ControllerBase
    {
        private readonly IBusServiceService _busServiceService;

        public BusServiceController(IBusServiceService busServiceService)
        {
            _busServiceService = busServiceService;
        }

        [HttpPost("request")]
        [Authorize(Roles = "Parent")]
        public async Task<ActionResult<ApiResponseDto<string>>> CreateBusServiceRequest([FromForm] CreateBusServiceRequestDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _busServiceService.CreateBusServiceRequestAsync(request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("process")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> ProcessBusServiceRequest([FromForm] ProcessBusServiceRequestDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _busServiceService.ProcessBusServiceRequestAsync(request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<BusServiceRequestDto>>>> GetBusServiceRequests()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var result = await _busServiceService.GetBusServiceRequestsByRoleAsync(userId, userRole!);
            return Ok(result);
        }

        [HttpGet("by-student/{studentId}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<BusServiceRequestDto>>>> GetRequestsByStudent([Range(1, int.MaxValue)] int studentId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _busServiceService.GetRequestsByStudentAsync(studentId);
            return Ok(result);
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<BusServiceRequestDto>>>> GetPendingRequests()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _busServiceService.GetPendingRequestsAsync();
            return Ok(result);
        }
    }
}