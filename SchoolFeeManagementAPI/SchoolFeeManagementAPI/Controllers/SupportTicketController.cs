using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.DTOs.Support;
using SchoolFeeManagementAPI.Interfaces.Services;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SupportTicketController : ControllerBase
    {
        private readonly ISupportTicketService _supportTicketService;

        public SupportTicketController(ISupportTicketService supportTicketService)
        {
            _supportTicketService = supportTicketService;
        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponseDto<string>>> CreateTicket([FromBody] CreateSupportTicketDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _supportTicketService.CreateTicketAsync(request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("update")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<string>>> UpdateTicket([FromBody] UpdateSupportTicketDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _supportTicketService.UpdateTicketAsync(request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<SupportTicketDto>>>> GetTickets()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _supportTicketService.GetTicketsAsync();
            return Ok(result);
        }

        [HttpGet("my-tickets")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<SupportTicketDto>>>> GetMyTickets()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _supportTicketService.GetTicketsByUserAsync(userId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponseDto<SupportTicketDto>>> GetTicket([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _supportTicketService.GetTicketByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost("notify-resolution/{id}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<string>>> NotifyResolution([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _supportTicketService.NotifyTicketResolutionAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }


    }
}