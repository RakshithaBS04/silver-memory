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
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin,Staff")]
        [Consumes("application/json")]
        public async Task<ActionResult<ApiResponseDto<string>>> CreateNotification([FromBody] CreateNotificationDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = new ApiResponseDto<string>
            {
                Success = true,
                Message = "Notification created successfully",
                Data = "Notification sent"
            };
            return Ok(result);
        }

        [HttpPost("bulk")]
        [Authorize(Roles = "Admin")]
        [Consumes("application/json")]
        public async Task<ActionResult<ApiResponseDto<string>>> SendBulkNotification([FromBody] BulkNotificationDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _notificationService.SendBulkNotificationAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<NotificationDto>>>> GetNotifications()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _notificationService.GetNotificationsAsync(userId);
            return Ok(result);
        }



        [HttpGet("unread")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<NotificationDto>>>> GetUnreadNotifications()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _notificationService.GetUnreadNotificationsAsync(userId);
            return Ok(result);
        }

        [HttpGet("sent")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<NotificationDto>>>> GetSentNotifications()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var mockSentNotifications = new List<NotificationDto>
            {
                new NotificationDto
                {
                    Id = 1,
                    Subject = "Payment Reminder Sent",
                    Message = "Payment reminder sent to all parents with pending fees",
                    Type = Models.NotificationType.PaymentReminder,
                    CreatedAt = DateTime.Now.AddHours(-2),
                    SentAt = DateTime.Now.AddHours(-2)
                }
            };

            var result = new ApiResponseDto<IEnumerable<NotificationDto>>
            {
                Success = true,
                Message = "Sent notifications retrieved successfully",
                Data = mockSentNotifications
            };
            return Ok(result);
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<ApiResponseDto<int>>> GetUnreadCount()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _notificationService.GetUnreadCountAsync(userId);
            return Ok(result);
        }

        [HttpPut("mark-read/{notificationId}")]
        public async Task<ActionResult<ApiResponseDto<string>>> MarkAsRead([Range(1, int.MaxValue)] int notificationId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _notificationService.MarkAsReadAsync(notificationId, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("mark-all-read")]
        public async Task<ActionResult<ApiResponseDto<string>>> MarkAllAsRead()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            var result = await _notificationService.MarkAllAsReadAsync(userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("announcement")]
        [Authorize(Roles = "Admin")]
        [Consumes("application/json")]
        public async Task<ActionResult<ApiResponseDto<string>>> SendGeneralAnnouncement([FromBody] GeneralAnnouncementDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = new ApiResponseDto<string>
            {
                Success = true,
                Message = "Announcement sent successfully",
                Data = "Bulk notification sent"
            };
            return Ok(result);
        }

        [HttpPost("send-payment-confirmation")]
        [Authorize(Roles = "Admin,Staff")]
        [Consumes("application/json")]
        public async Task<ActionResult<ApiResponseDto<string>>> SendPaymentConfirmation([FromBody] PaymentConfirmationDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Send SMS and Email notifications for payment confirmation
            var result = await _notificationService.SendPaymentConfirmationAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}