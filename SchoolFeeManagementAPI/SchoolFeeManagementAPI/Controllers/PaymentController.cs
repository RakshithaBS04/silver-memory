using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolFeeManagementAPI.DTOs.Payment;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Services;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet("fee-options/{studentId}")]
        public async Task<ActionResult<ApiResponseDto<FeeSelectionDto>>> GetFeeOptions([Range(1, int.MaxValue)] int studentId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _paymentService.GetFeeOptionsAsync(studentId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("online-payment")]
        [Authorize(Roles = "Parent")]
        public async Task<ActionResult<ApiResponseDto<OnlinePaymentResponseDto>>> InitiateOnlinePayment([FromBody] OnlinePaymentDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _paymentService.InitiateOnlinePaymentAsync(request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("manual-payment")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<PaymentResponseDto>>> RecordManualPayment([FromForm] ManualPaymentDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _paymentService.RecordManualPaymentAsync(request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("history/{studentId}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<PaymentHistoryDto>>> GetPaymentHistory([Range(1, int.MaxValue)] int studentId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _paymentService.GetPaymentHistoryAsync(studentId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<PaymentResponseDto>>>> GetAllPayments(
            [FromQuery] int? studentId = null,
            [FromQuery] string? status = null,
            [FromQuery] string? search = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null)
        {
            var result = await _paymentService.GetAllPaymentsAsync(studentId, status, search, month, year);
            return Ok(result);
        }

        [HttpGet("overdue")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<PaymentResponseDto>>>> GetOverduePayments()
        {
            var result = await _paymentService.GetOverduePaymentsAsync();
            return Ok(result);
        }

        [HttpGet("receipt/{paymentId}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult> DownloadReceipt([Range(1, int.MaxValue)] int paymentId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _paymentService.GetReceiptAsync(paymentId);
            if (!result.Success || result.Data == null)
                return NotFound("Receipt not found");

            return File(result.Data.PdfData, "application/pdf", result.Data.FileName);
        }

        [HttpPost("generate-receipt/{paymentId}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<string>>> GenerateReceipt([Range(1, int.MaxValue)] int paymentId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _paymentService.GenerateReceiptAsync(paymentId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("send-reminders")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> SendPaymentReminders()
        {
            var result = await _paymentService.SendPaymentRemindersAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("statistics")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetPaymentStatistics(
            [FromQuery] int? classId = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null)
        {
            var result = await _paymentService.GetPaymentStatisticsAsync(classId, month, year);
            return Ok(result);
        }



        [HttpPost("update-status/{paymentId}")]
        [Authorize(Roles = "Admin")] 
        public async Task<ActionResult<ApiResponseDto<string>>> UpdatePaymentStatus([Range(1, int.MaxValue)] int paymentId, [FromForm] object paymentData)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
      
            var result = await _paymentService.UpdatePaymentStatusAsync(paymentId, paymentData);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("test-notifications")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> TestNotifications()
        {
            var result = await _paymentService.TestNotificationsAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}