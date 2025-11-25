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
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpPost("upload")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<string>>> UploadDocument([FromForm] UploadDocumentDto request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var result = await _documentService.UploadDocumentAsync(request, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<DocumentDto>>>> GetDocuments()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _documentService.GetDocumentsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<DocumentDto>>> GetDocument([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _documentService.GetDocumentByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("download/{id}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult> DownloadDocument([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _documentService.DownloadDocumentAsync(id, userId);
            
            if (!result.Success)
                return BadRequest(result);

            var document = await _documentService.GetDocumentByIdAsync(id);
            var fileName = document.Data?.FileName ?? "document";
            var contentType = document.Data?.ContentType ?? "application/octet-stream";

            return File(result.Data!, contentType, fileName);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponseDto<string>>> DeleteDocument([Range(1, int.MaxValue)] int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _documentService.DeleteDocumentAsync(id, userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("by-student/{studentId}")]
        [Authorize(Roles = "Admin,Staff,Parent")]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<DocumentDto>>>> GetDocumentsByStudent([Range(1, int.MaxValue)] int studentId)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _documentService.GetDocumentsByStudentAsync(studentId);
            return Ok(result);
        }

        [HttpGet("parent-documents")]
        [Authorize(Roles = "Parent")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetParentDocuments()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) || userId <= 0)
                return Unauthorized("Invalid user");
            
            var result = await _documentService.GetParentDocumentsAsync(userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}