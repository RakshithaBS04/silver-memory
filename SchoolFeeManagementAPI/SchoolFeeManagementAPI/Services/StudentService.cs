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
        private readonly IPaymentRepository _paymentRepository;
        private readonly IFeeStructureRepository _feeStructureRepository;
        private readonly ISmsService _smsService;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository studentRepository, IClassSectionRepository classSectionRepository, 
                            IUserRepository userRepository, IPaymentRepository paymentRepository, IFeeStructureRepository feeStructureRepository,
                            ISmsService smsService, IEmailService emailService, IMapper mapper, ILogger<StudentService> logger)
        {
            _studentRepository = studentRepository;
            _classSectionRepository = classSectionRepository;
            _userRepository = userRepository;
            _paymentRepository = paymentRepository;
            _feeStructureRepository = feeStructureRepository;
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
                
                // Create payment records for the approved student
                await CreatePaymentRecordsForStudentAsync(student);
            
                var parentUser = student.ParentUserId.HasValue ? 
                    await _userRepository.GetByIdAsync(student.ParentUserId.Value) : null;
  
                var smsMessage = $"Congratulations! Your child {student.FirstName} {student.LastName} has been approved for admission. Student ID: {student.StudentId}. Please register as a parent using this Student ID at our parent portal.";
                
                var emailSubject = "Student Admission Approved";
                var emailMessage = $@"Dear {student.ParentName}

Your child has been approved and this is the StudentUniqueId-{student.StudentId}

Keep it for future reference

Best regards,
School Administration";
                
                // Send SMS notification (always to verified number for Twilio trial)
                _logger.LogInformation($"Sending approval SMS for student {student.StudentId} ({student.FirstName} {student.LastName})");
                
                try
                {
                    var smsResult = await _smsService.SendSmsAsync(student.ParentContact ?? "default", smsMessage);
                    
                    if (smsResult)
                    {
                        _logger.LogInformation($"✅ SMS sent successfully for student {student.StudentId}");
                    }
                    else
                    {
                        _logger.LogWarning($"❌ Failed to send SMS for student {student.StudentId}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ Exception occurred while sending SMS for student {student.StudentId}: {ex.Message}");
                }
                
                // Send Email notification to registered parent email
                if (!string.IsNullOrEmpty(student.ParentEmail))
                {
                    _logger.LogInformation($"Sending approval email to registered address: {student.ParentEmail} for student {student.StudentId}");
                    var emailResult = await _emailService.SendEmailAsync(student.ParentEmail, emailSubject, emailMessage);
                    
                    if (emailResult)
                    {
                        _logger.LogInformation($"✅ Email sent successfully to {student.ParentEmail}");
                    }
                    else
                    {
                        _logger.LogWarning($"❌ Failed to send email to {student.ParentEmail}");
                    }
                }
                else
                {
                    _logger.LogWarning($"No parent email provided for student {student.StudentId}");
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
            else if (userRole == "Parent")
            {
                // Parent can only see their own children
                students = await _studentRepository.GetByParentUserIdAsync(userId);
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

        public async Task<ApiResponseDto<object>> GetConsolidatedStudentDataAsync(int userId, string userRole)
        {
            try
            {
                // Get students based on role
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
                        students = new List<Student>();
                    }
                    else
                    {
                        students = await _studentRepository.GetByClassSectionAsync(staff.ClassSectionId.Value);
                    }
                }
                else if (userRole == "Parent")
                {
                    students = await _studentRepository.GetByParentUserIdAsync(userId);
                }
                else
                {
                    return ApiResponseDto<object>.ErrorResponse("Unauthorized access");
                }

                // Get class sections
                var classSections = await _classSectionRepository.GetAllAsync();

                // Get pending approvals (only for Admin)
                var pendingStudents = userRole == "Admin" ? 
                    await _studentRepository.GetPendingApprovalsAsync() : 
                    new List<Student>();

                // Get payments for all students
                var allPayments = new List<Payment>();
                foreach (var student in students)
                {
                    var studentPayments = await _paymentRepository.GetByStudentIdAsync(student.Id);
                    allPayments.AddRange(studentPayments);
                }

                var consolidatedData = new
                {
                    Students = _mapper.Map<List<StudentDto>>(students),
                    ClassSections = _mapper.Map<List<ClassSectionDto>>(classSections),
                    PendingApprovals = _mapper.Map<List<StudentDto>>(pendingStudents),
                    ParentData = userRole == "Parent" ? new
                    {
                        Children = students.Select(s => {
                            var studentPayments = allPayments.Where(p => p.StudentId == s.Id).ToList();
                            var paidAmount = studentPayments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.AmountPaid);
                            var pendingAmount = studentPayments.Where(p => p.Status == PaymentStatus.Pending).Sum(p => p.Balance);
                            var hasOverdue = studentPayments.Any(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.Now);
                            return new
                            {
                                Id = s.Id,
                                Name = $"{s.FirstName} {s.LastName}",
                                Class = s.ClassSection?.Class.ToString() ?? "N/A",
                                Section = s.ClassSection?.Section ?? "A",
                                PendingFees = pendingAmount,
                                HasOverdueFees = hasOverdue,
                                PaidAmount = paidAmount
                            };
                        }).ToList(),
                        TotalPendingFees = students.SelectMany(s => allPayments.Where(p => p.StudentId == s.Id && p.Status == PaymentStatus.Pending)).Sum(p => p.Balance),
                        OverduePayments = students.SelectMany(s => allPayments.Where(p => p.StudentId == s.Id && p.Status == PaymentStatus.Pending && p.DueDate < DateTime.Now)).Count()
                    } : null,
                    Payments = allPayments.Where(p => p.Status == PaymentStatus.Paid).Select(p => new
                    {
                        Id = p.Id,
                        StudentId = p.StudentId,
                        Amount = p.AmountPaid,
                        Date = p.PaidDate?.ToString("yyyy-MM-dd") ?? p.CreatedAt.ToString("yyyy-MM-dd"),
                        Status = "Paid",
                        PaymentMethod = p.PaymentMethod?.ToString() ?? "Online",
                        ReceiptNumber = $"RCP{p.Id}"
                    }).ToList()
                };

                return ApiResponseDto<object>.SuccessResponse(consolidatedData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting consolidated student data");
                return ApiResponseDto<object>.ErrorResponse($"Error loading student data: {ex.Message}");
            }
        }

        private async Task CreatePaymentRecordsForStudentAsync(Student student)
        {
            try
            {
                _logger.LogInformation($"Creating payment records for approved student {student.StudentId}");
                
                var feeStructure = await _feeStructureRepository.GetByClassSectionIdAsync(student.ClassSectionId);
                if (feeStructure == null)
                {
                    _logger.LogWarning($"No fee structure found for class section {student.ClassSectionId}");
                    return;
                }

                var busFee = CalculateBusFeeForStudent(student, feeStructure);
                var monthlyTuition = Math.Round(feeStructure.TuitionFee / 10, 2);
                var monthlyLibrary = Math.Round(feeStructure.LibraryFee / 10, 2);
                var academicYear = DateTime.Now.Month >= 6 ? DateTime.Now.Year : DateTime.Now.Year - 1;
                var startDate = new DateTime(academicYear, 6, 15);

                // Create 10 monthly payment records (June to March)
                for (int i = 0; i < 10; i++)
                {
                    var dueDate = startDate.AddMonths(i);
                    if (dueDate.Month == 4) dueDate = dueDate.AddMonths(2); // Skip April

                    // Tuition Fee Payment
                    var tuitionPayment = new Payment
                    {
                        StudentId = student.Id,
                        FeeType = "Tuition Fee",
                        PaymentFrequency = "Monthly",
                        TuitionFee = monthlyTuition,
                        LibraryFee = 0,
                        BusFee = 0,
                        TotalAmount = monthlyTuition,
                        Balance = monthlyTuition,
                        DueDate = dueDate,
                        Status = PaymentStatus.Pending,
                        PaymentMonth = dueDate.Month,
                        PaymentYear = dueDate.Year,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    await _paymentRepository.AddAsync(tuitionPayment);

                    // Library Fee Payment
                    var libraryPayment = new Payment
                    {
                        StudentId = student.Id,
                        FeeType = "Library Fee",
                        PaymentFrequency = "Monthly",
                        TuitionFee = 0,
                        LibraryFee = monthlyLibrary,
                        BusFee = 0,
                        TotalAmount = monthlyLibrary,
                        Balance = monthlyLibrary,
                        DueDate = dueDate,
                        Status = PaymentStatus.Pending,
                        PaymentMonth = dueDate.Month,
                        PaymentYear = dueDate.Year,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    await _paymentRepository.AddAsync(libraryPayment);
                }

                // Create Bus Fee payment if applicable (one-time)
                if (student.UsesBusService && busFee > 0)
                {
                    var busPayment = new Payment
                    {
                        StudentId = student.Id,
                        FeeType = "Bus Fee",
                        PaymentFrequency = "OneTime",
                        TuitionFee = 0,
                        LibraryFee = 0,
                        BusFee = busFee,
                        TotalAmount = busFee,
                        Balance = busFee,
                        DueDate = startDate,
                        Status = PaymentStatus.Pending,
                        PaymentMonth = startDate.Month,
                        PaymentYear = startDate.Year,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    await _paymentRepository.AddAsync(busPayment);
                }

                _logger.LogInformation($"✅ Created payment records for student {student.StudentId}: 20 monthly payments + {(student.UsesBusService ? "1 bus fee" : "no bus fee")}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to create payment records for student {student.StudentId}: {ex.Message}");
            }
        }

        private decimal CalculateBusFeeForStudent(Student student, FeeStructure feeStructure)
        {
            if (!student.UsesBusService || !student.DistanceFromSchool.HasValue)
                return 0;

            return student.DistanceFromSchool.Value switch
            {
                < 5 => feeStructure.BusFeeUnder5Km,
                <= 10 => feeStructure.BusFee5To10Km,
                <= 20 => feeStructure.BusFee10To20Km,
                _ => feeStructure.BusFeeAbove20Km
            };
        }
    }
}