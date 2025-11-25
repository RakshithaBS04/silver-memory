using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.DTOs.Student;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        private readonly string[] _allowedExtensions = { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
        private readonly long _maxFileSize = 10 * 1024 * 1024; // 10MB

        public DocumentService(IDocumentRepository documentRepository, IStudentRepository studentRepository, IFileService fileService, IMapper mapper)
        {
            _documentRepository = documentRepository;
            _studentRepository = studentRepository;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<string>> UploadDocumentAsync(UploadDocumentDto request, int userId)
        {
            if (!_fileService.IsValidFileType(request.File.FileName, _allowedExtensions))
                return ApiResponseDto<string>.ErrorResponse("Invalid file type. Allowed: PDF, DOC, DOCX, JPG, PNG");

            if (!_fileService.IsValidFileSize(request.File.Length, _maxFileSize))
                return ApiResponseDto<string>.ErrorResponse("File size exceeds 10MB limit");

            var filePath = await _fileService.SaveFileAsync(request.File, "documents");

            var document = new Document
            {
                FileName = request.File.FileName,
                FilePath = filePath,
                DocumentType = request.DocumentType,
                Description = request.Description,
                FileSize = request.File.Length,
                ContentType = _fileService.GetContentType(request.File.FileName),
                StudentId = request.StudentId,
                UploadedByUserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _documentRepository.AddAsync(document);
            return ApiResponseDto<string>.SuccessResponse("", "Document uploaded successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<DocumentDto>>> GetDocumentsAsync()
        {
            var documents = await _documentRepository.GetAllAsync();
            var documentDtos = _mapper.Map<List<DocumentDto>>(documents);
            return ApiResponseDto<IEnumerable<DocumentDto>>.SuccessResponse(documentDtos);
        }

        public async Task<ApiResponseDto<DocumentDto>> GetDocumentByIdAsync(int documentId)
        {
            var document = await _documentRepository.GetByIdAsync(documentId);
            if (document == null)
                return ApiResponseDto<DocumentDto>.ErrorResponse("Document not found");

            var documentDto = _mapper.Map<DocumentDto>(document);
            return ApiResponseDto<DocumentDto>.SuccessResponse(documentDto);
        }

        public async Task<ApiResponseDto<byte[]>> DownloadDocumentAsync(int documentId, int userId)
        {
            var document = await _documentRepository.GetByIdAsync(documentId);
            if (document == null)
                return ApiResponseDto<byte[]>.ErrorResponse("Document not found");


            try
            {
                var fileBytes = await _fileService.GetFileAsync(document.FilePath);
                return ApiResponseDto<byte[]>.SuccessResponse(fileBytes);
            }
            catch (FileNotFoundException)
            {
                return ApiResponseDto<byte[]>.ErrorResponse("File not found on server");
            }
        }

        public async Task<ApiResponseDto<string>> DeleteDocumentAsync(int documentId, int userId)
        {
            var document = await _documentRepository.GetByIdAsync(documentId);
            if (document == null)
                return ApiResponseDto<string>.ErrorResponse("Document not found");


            await _fileService.DeleteFileAsync(document.FilePath);
            await _documentRepository.DeleteAsync(document);

            return ApiResponseDto<string>.SuccessResponse("", "Document deleted successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<DocumentDto>>> GetDocumentsByStudentAsync(int studentId)
        {
            var documents = await _documentRepository.GetByStudentIdAsync(studentId);
            var documentDtos = _mapper.Map<List<DocumentDto>>(documents);
            return ApiResponseDto<IEnumerable<DocumentDto>>.SuccessResponse(documentDtos);
        }

        public async Task<ApiResponseDto<object>> GetParentDocumentsAsync(int userId)
        {
            try
            {
                // Get parent's students
                var students = await _studentRepository.GetByParentUserIdAsync(userId);
                if (!students.Any())
                {
                    return ApiResponseDto<object>.ErrorResponse("No students found for this parent");
                }

                var student = students.First();
                
                // Get documents for the student
                var documents = await _documentRepository.GetByStudentIdAsync(student.Id);
                
                var consolidatedData = new
                {
                    Students = _mapper.Map<List<StudentDto>>(students),
                    Documents = _mapper.Map<List<DocumentDto>>(documents),
                    StudentId = student.Id
                };
                
                return ApiResponseDto<object>.SuccessResponse(consolidatedData);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<object>.ErrorResponse($"Error loading parent documents: {ex.Message}");
            }
        }
    }
}