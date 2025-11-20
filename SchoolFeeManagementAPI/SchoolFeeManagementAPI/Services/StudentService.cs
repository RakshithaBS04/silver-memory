using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Student;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;
using SchoolFeeManagementAPI.Utilities;

namespace SchoolFeeManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassSectionRepository _classSectionRepository;
        private readonly IUserRepository _userRepository;
        private readonly ISmsService _smsService;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository studentRepository, IClassSectionRepository classSectionRepository, 
                            IUserRepository userRepository, ISmsService smsService, IEmailService emailService, 
                            IMapper mapper, ILogger<StudentService> logger)
        {
            _studentRepository = studentRepository;
            _classSectionRepository = classSectionRepository;
            _userRepository = userRepository;
            _smsService = smsService;
            _emailService = emailService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponseDto<string>> RegisterStudentAsync(StudentRegistrationDto request)
        {
            if (request.UsesBusService && (!request.DistanceFromSchool.HasValue || request.DistanceFromSchool <= 0))
                return ApiResponseDto<string>.ErrorResponse("Distance from school is required when bus service is selected");

            var classSection = await _classSectionRepository.GetByClassAndSectionAsync(request.Class, request.Section);
            if (classSection == null)
                return ApiResponseDto<string>.ErrorResponse("Invalid class or section");

            if (!AgeValidator.IsAgeAppropriateForClass(request.DateOfBirth, request.Class))
            {
                var expectedAge = AgeValidator.GetExpectedAgeRange(request.Class);
                var actualAge = AgeValidator.CalculateAge(request.DateOfBirth);
                return ApiResponseDto<string>.ErrorResponse($"Student age ({actualAge} years) is not appropriate for Class {request.Class}. Expected age range: {expectedAge}");
            }

            var student = _mapper.Map<Student>(request);
            student.ClassSectionId = classSection.Id;
            student.StudentId = await _studentRepository.GenerateStudentIdAsync(request.Class, request.Section);
            student.Status = StudentStatus.Pending;
            
            // Set distance to 0 if bus service is false
            if (!student.UsesBusService)
                student.DistanceFromSchool = 0;
   
            student.DateOfBirth = student.DateOfBirth.Date;
            student.AdmissionDate = student.AdmissionDate.Date;

            // link with parent user
            var parentUser = await _userRepository.GetByEmailAsync($"{request.ParentName.Replace(" ", "").ToLower()}@email.com");
            if (parentUser != null && parentUser.Role == UserRole.Parent)
                student.ParentUserId = parentUser.Id;

            await _studentRepository.AddAsync(student);
            return ApiResponseDto<string>.SuccessResponse(student.StudentId, "Student registered successfully. Awaiting approval.");
        }

        public async Task<ApiResponseDto<string>> ApproveStudentAsync(StudentApprovalDto request)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null)
                return ApiResponseDto<string>.ErrorResponse("Student not found");

            _logger.LogInformation($"Processing approval for student {student.StudentId} - {student.FirstName} {student.LastName}");
            
            student.Status = request.Status;
            await _studentRepository.UpdateAsync(student);

            if (request.Status == StudentStatus.Approved)
            {
                await _classSectionRepository.UpdateStudentCountAsync(student.ClassSectionId);
            
                var parentUser = student.ParentUserId.HasValue ? 
                    await _userRepository.GetByIdAsync(student.ParentUserId.Value) : null;
  
                var smsMessage = $"Congratulations! Your child {student.FirstName} {student.LastName} has been approved for admission. Student ID: {student.StudentId}. Please register as a parent using this Student ID at our parent portal.";
                
                var emailSubject = "Student Admission Approved";
                var emailMessage = $@"Dear {student.ParentName}

Your child has been approved and this is the StudentUniqueId-{student.StudentId}

Keep it for future reference

Best regards,
School Administration";
                
                // Send SMS notification
                _logger.LogInformation($"Attempting to send SMS to {student.ParentContact} for student {student.StudentId}");
                _logger.LogInformation($"SMS Message: {smsMessage}");
                
                try
                {
                    var smsResult = await _smsService.SendSmsAsync(student.ParentContact, smsMessage);
                    
                    if (smsResult)
                    {
                        _logger.LogInformation($"✅ SMS sent successfully to {student.ParentContact}");
                    }
                    else
                    {
                        _logger.LogError($"❌ SMS sending failed to {student.ParentContact} - Service returned false");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ Exception occurred while sending SMS to {student.ParentContact}: {ex.Message}");
                }
                
                // Send Email notification to parent email
                if (!string.IsNullOrEmpty(student.ParentEmail))
                {
                    _logger.LogInformation($"Sending approval email to {student.ParentEmail} for student {student.StudentId}");
                    var emailResult = await _emailService.SendEmailAsync(student.ParentEmail, emailSubject, emailMessage);
                    
                    if (emailResult)
                    {
                        _logger.LogInformation($"Email sent successfully to {student.ParentEmail}");
                    }
                    else
                    {
                        _logger.LogWarning($"Failed to send email to {student.ParentEmail}");
                    }
                }
                else
                {
                    _logger.LogInformation($"No parent email provided for student {student.StudentId}, only SMS will be sent");
                }
            }

            return ApiResponseDto<string>.SuccessResponse("", $"Student {request.Status.ToString().ToLower()} successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<StudentDto>>> GetStudentsAsync(int userId, string userRole)
        {
            IEnumerable<Student> students;
            
            if (userRole == "Admin")
            {
                students = await _studentRepository.GetAllAsync();
            }
            else if (userRole == "Staff")
            {
                var staff = await _userRepository.GetByIdAsync(userId);
                if (staff?.ClassSectionId == null)
                {
                    return ApiResponseDto<IEnumerable<StudentDto>>.ErrorResponse("Staff member not assigned to any class");
                }
                
                students = await _studentRepository.GetByClassSectionAsync(staff.ClassSectionId.Value);
            }
            else
            {
                return ApiResponseDto<IEnumerable<StudentDto>>.ErrorResponse("Unauthorized access");
            }
            
            _logger.LogInformation($"Found {students.Count()} students for {userRole} user {userId}");
            
            var studentDtos = _mapper.Map<List<StudentDto>>(students);
            return ApiResponseDto<IEnumerable<StudentDto>>.SuccessResponse(studentDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<StudentDto>>> GetPendingApprovalsAsync()
        {
            var pendingStudents = await _studentRepository.GetPendingApprovalsAsync();
            var studentDtos = _mapper.Map<List<StudentDto>>(pendingStudents);
            return ApiResponseDto<IEnumerable<StudentDto>>.SuccessResponse(studentDtos);
        }

        public async Task<ApiResponseDto<StudentDto>> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                return ApiResponseDto<StudentDto>.ErrorResponse("Student not found");

            var studentDto = _mapper.Map<StudentDto>(student);
            return ApiResponseDto<StudentDto>.SuccessResponse(studentDto);
        }

        public async Task<ApiResponseDto<IEnumerable<StudentDto>>> GetStudentsByParentAsync(int parentUserId)
        {
            var students = await _studentRepository.GetByParentUserIdAsync(parentUserId);
            var studentDtos = _mapper.Map<List<StudentDto>>(students);
            return ApiResponseDto<IEnumerable<StudentDto>>.SuccessResponse(studentDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<StudentDto>>> GetStudentsByClassSectionAsync(int classSectionId)
        {
            var students = await _studentRepository.GetByClassSectionAsync(classSectionId);
            var studentDtos = _mapper.Map<List<StudentDto>>(students);
            return ApiResponseDto<IEnumerable<StudentDto>>.SuccessResponse(studentDtos);
        }

        public async Task<ApiResponseDto<string>> LinkParentToStudentAsync(string studentId, int parentUserId)
        {
            var student = await _studentRepository.GetByStudentIdAsync(studentId);
            if (student == null)
                return ApiResponseDto<string>.ErrorResponse("Student not found");

            var parent = await _userRepository.GetByIdAsync(parentUserId);
            if (parent == null || parent.Role != UserRole.Parent)
                return ApiResponseDto<string>.ErrorResponse("Parent user not found");

            student.ParentUserId = parentUserId;
            await _studentRepository.UpdateAsync(student);

            _logger.LogInformation($"Successfully linked parent {parentUserId} to student {student.Id} (StudentId: {studentId})");
            return ApiResponseDto<string>.SuccessResponse("", "Parent linked to student successfully");
        }
    }
}