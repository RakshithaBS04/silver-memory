using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Auth;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.DTOs.Student;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IClassSectionRepository _classSectionRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IFeeStructureRepository _feeStructureRepository;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, IStudentRepository studentRepository, IClassSectionRepository classSectionRepository,
                          IPaymentRepository paymentRepository, IFeeStructureRepository feeStructureRepository,
                          IEmailService emailService, ISmsService smsService, IMapper mapper, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _studentRepository = studentRepository;
            _classSectionRepository = classSectionRepository;
            _paymentRepository = paymentRepository;
            _feeStructureRepository = feeStructureRepository;
            _emailService = emailService;
            _smsService = smsService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponseDto<IEnumerable<UserDto>>> GetUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var userDtos = _mapper.Map<List<UserDto>>(users);
            return ApiResponseDto<IEnumerable<UserDto>>.SuccessResponse(userDtos);
        }

        public async Task<ApiResponseDto<UserDto>> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return ApiResponseDto<UserDto>.ErrorResponse("User not found");

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponseDto<UserDto>.SuccessResponse(userDto);
        }

        public async Task<ApiResponseDto<UserDto>> GetUserProfileAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ApiResponseDto<UserDto>.ErrorResponse("User not found");

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponseDto<UserDto>.SuccessResponse(userDto);
        }

        public async Task<ApiResponseDto<string>> UpdateUserProfileAsync(int userId, UpdateProfileDto request)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ApiResponseDto<string>.ErrorResponse("User not found");

            if (!string.IsNullOrEmpty(request.FirstName))
                user.FirstName = request.FirstName;
            
            if (!string.IsNullOrEmpty(request.LastName))
                user.LastName = request.LastName;
            
            if (!string.IsNullOrEmpty(request.PhoneNumber))
                user.PhoneNumber = request.PhoneNumber;

            await _userRepository.UpdateAsync(user);
            return ApiResponseDto<string>.SuccessResponse("", "Profile updated successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<UserDto>>> GetUsersByRoleAsync(string role)
        {
            if (!Enum.TryParse<UserRole>(role, true, out var userRole))
                return ApiResponseDto<IEnumerable<UserDto>>.ErrorResponse("Invalid role");

            var users = await _userRepository.GetByRoleAsync(userRole);
            var userDtos = _mapper.Map<List<UserDto>>(users);
            return ApiResponseDto<IEnumerable<UserDto>>.SuccessResponse(userDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<UserDto>>> GetStaffByClassSectionAsync(int classSectionId)
        {
            var staff = await _userRepository.GetStaffByClassSectionAsync(classSectionId);
            var staffDtos = _mapper.Map<List<UserDto>>(staff);
            return ApiResponseDto<IEnumerable<UserDto>>.SuccessResponse(staffDtos);
        }

        public async Task<ApiResponseDto<string>> AssignClassToStaffAsync(int userId, int classSectionId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ApiResponseDto<string>.ErrorResponse("User not found");

            if (user.Role != UserRole.Staff)
                return ApiResponseDto<string>.ErrorResponse("User is not a staff member");

            user.ClassSectionId = classSectionId;
            await _userRepository.UpdateAsync(user);

            return ApiResponseDto<string>.SuccessResponse("", "Class assigned successfully");
        }

        public async Task<ApiResponseDto<string>> DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ApiResponseDto<string>.ErrorResponse("User not found");

            if (user.Role == UserRole.Admin)
                return ApiResponseDto<string>.ErrorResponse("Cannot delete admin user");

            await _userRepository.DeleteAsync(user);
            return ApiResponseDto<string>.SuccessResponse("", "User deleted successfully");
        }

        public async Task<ApiResponseDto<string>> ApproveUserAsync(UserApprovalDto request)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
                return ApiResponseDto<string>.ErrorResponse("User not found");

            _logger.LogInformation($"Processing approval for user {user.Id} - {user.FirstName} {user.LastName}");
            
            user.IsApproved = request.IsApproved;
            
            // If approving a parent, link them to their student
            if (request.IsApproved && user.Role == UserRole.Parent)
            {
                _logger.LogInformation($"Approving parent {user.Id} - {user.FirstName} {user.LastName}, Email: {user.Email}");
                
                try
                {
                    Student? student = null;
                    
                    // First try to link by TempStudentId if available
                    if (!string.IsNullOrEmpty(user.TempStudentId))
                    {
                        student = await _studentRepository.GetByStudentIdAsync(user.TempStudentId);
                        if (student != null)
                        {
                            _logger.LogInformation($"Found student by TempStudentId: {user.TempStudentId}");
                        }
                    }
                    
                    // If not found by TempStudentId, try to match by parent email
                    if (student == null)
                    {
                        var allStudents = await _studentRepository.GetAllAsync();
                        student = allStudents.FirstOrDefault(s => 
                            s.Status == StudentStatus.Approved && 
                            s.ParentUserId == null && 
                            !string.IsNullOrEmpty(s.ParentEmail) && 
                            s.ParentEmail.Equals(user.Email, StringComparison.OrdinalIgnoreCase));
                        
                        if (student != null)
                        {
                            _logger.LogInformation($"Found student by matching parent email: {user.Email} -> {student.FirstName} {student.LastName}");
                        }
                    }
                    
                    // If still not found, try to match by parent name similarity
                    if (student == null)
                    {
                        var allStudents = await _studentRepository.GetAllAsync();
                        student = allStudents.FirstOrDefault(s => 
                            s.Status == StudentStatus.Approved && 
                            s.ParentUserId == null && 
                            !string.IsNullOrEmpty(s.ParentName) && 
                            (s.ParentName.Contains(user.FirstName, StringComparison.OrdinalIgnoreCase) || 
                             s.ParentName.Contains(user.LastName, StringComparison.OrdinalIgnoreCase)));
                        
                        if (student != null)
                        {
                            _logger.LogInformation($"Found student by matching parent name: {user.FirstName} {user.LastName} -> {student.FirstName} {student.LastName} (Parent: {student.ParentName})");
                        }
                    }
                    
                    if (student != null)
                    {
                        student.ParentUserId = user.Id;
                        await _studentRepository.UpdateAsync(student);
                        _logger.LogInformation($"✅ Successfully linked parent {user.Id} ({user.FirstName} {user.LastName}) to student {student.Id} ({student.FirstName} {student.LastName})");
                        
                        // Ensure payment records exist for the student
                        await EnsurePaymentRecordsExistAsync(student);
                        
                        // Clear the temp student ID
                        user.TempStudentId = null;
                    }
                    else
                    {
                        _logger.LogWarning($"❌ No matching student found for parent {user.Id} ({user.FirstName} {user.LastName}, Email: {user.Email})");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ Failed to link parent {user.Id} to student: {ex.Message}");
                }
            }
            
            await _userRepository.UpdateAsync(user);

            if (request.IsApproved)
            {
                // Send approval notifications
                var smsMessage = $"Congratulations! Your {user.Role} account has been approved. You can now login to the school portal with your registered email and password.";
                var emailSubject = "Account Approved - School Fee Management";
                var emailMessage = $@"Dear {user.FirstName} {user.LastName},

                 Congratulations! Your {user.Role} account has been approved by the administrator.

                 You can now login to the school portal using:
                 - Email: {user.Email}
                 - Password: Your registered password

                 Welcome to our school management system!

                 Best regards,
                 School Administration";
                
                // Send notifications in background to avoid blocking the approval process
                _ = Task.Run(async () => {
                    try
                    {
                        // Send SMS notification (always to verified number for Twilio trial)
                        _logger.LogInformation($"Sending approval SMS for user {user.Id} ({user.FirstName} {user.LastName})");
                        var smsResult = await _smsService.SendSmsAsync(user.PhoneNumber ?? "default", smsMessage);
                        
                        if (smsResult)
                        {
                            _logger.LogInformation($"✅ SMS sent successfully for user {user.Id}");
                        }
                        else
                        {
                            _logger.LogWarning($"❌ Failed to send SMS for user {user.Id}");
                        }
                        
                        // Send Email notification to registered email
                        _logger.LogInformation($"Sending approval email to registered address: {user.Email} for user {user.Id}");
                        var emailResult = await _emailService.SendEmailAsync(user.Email, emailSubject, emailMessage);
                        
                        if (emailResult)
                        {
                            _logger.LogInformation($"✅ Email sent successfully to {user.Email}");
                        }
                        else
                        {
                            _logger.LogWarning($"❌ Failed to send email to {user.Email}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error sending notifications for user {user.Id}");
                    }
                });
            }

            return ApiResponseDto<string>.SuccessResponse("", $"User {(request.IsApproved ? "approved" : "rejected")} successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<PendingUserDto>>> GetPendingApprovalsAsync()
        {
            var pendingUsers = await _userRepository.GetPendingApprovalsAsync();
            var userDtos = _mapper.Map<List<PendingUserDto>>(pendingUsers);
            return ApiResponseDto<IEnumerable<PendingUserDto>>.SuccessResponse(userDtos);
        }

        public async Task<ApiResponseDto<object>> GetMainUsersDataAsync()
        {
            try
            {
                // Get all users
                var users = await _userRepository.GetAllAsync();
                
                // Get pending user approvals
                var pendingUsers = await _userRepository.GetPendingApprovalsAsync();
                
                // Get pending student approvals
                var pendingStudents = await _studentRepository.GetPendingApprovalsAsync();
                
                // Get class sections
                var classSections = await _classSectionRepository.GetAllAsync();
                
                var consolidatedData = new
                {
                    Users = _mapper.Map<List<UserDto>>(users),
                    PendingUserApprovals = _mapper.Map<List<PendingUserDto>>(pendingUsers),
                    PendingStudentApprovals = _mapper.Map<List<StudentDto>>(pendingStudents),
                    ClassSections = _mapper.Map<List<ClassSectionDto>>(classSections)
                };
                
                return ApiResponseDto<object>.SuccessResponse(consolidatedData);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<object>.ErrorResponse($"Error loading users data: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<string>> TestNotificationsAsync()
        {
            try
            {
                _logger.LogInformation("🔄 Testing email and SMS services...");
                
                // Test email
                var emailResult = await _emailService.SendEmailAsync(
                    "test@example.com",
                    "Test Email - Sri Vani School",
                    "This is a test email to verify email functionality is working."
                );
                
                // Test SMS
                var smsResult = await _smsService.SendSmsAsync(
                    "+918217000620",
                    "Test SMS from Sri Vani School - Email and SMS services are working!"
                );
                
                var message = $"Email: {(emailResult ? "✅ Success" : "❌ Failed")}, SMS: {(smsResult ? "✅ Success" : "❌ Failed")}";
                _logger.LogInformation($"Test results - {message}");
                
                return ApiResponseDto<string>.SuccessResponse("", message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Test failed: {Message}", ex.Message);
                return ApiResponseDto<string>.ErrorResponse($"Test failed: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<string>> LinkParentToStudentAsync(int parentUserId, string studentId)
        {
            try
            {
                var parent = await _userRepository.GetByIdAsync(parentUserId);
                if (parent == null || parent.Role != UserRole.Parent)
                    return ApiResponseDto<string>.ErrorResponse("Parent user not found");

                var student = await _studentRepository.GetByStudentIdAsync(studentId);
                if (student == null)
                    return ApiResponseDto<string>.ErrorResponse("Student not found");

                // Link parent to student
                student.ParentUserId = parentUserId;
                await _studentRepository.UpdateAsync(student);

                // Ensure payment records exist
                await EnsurePaymentRecordsExistAsync(student);

                _logger.LogInformation($"Successfully linked parent {parentUserId} ({parent.FirstName} {parent.LastName}) to student {student.Id} ({student.FirstName} {student.LastName})");
                
                return ApiResponseDto<string>.SuccessResponse("", $"Parent {parent.FirstName} {parent.LastName} successfully linked to student {student.FirstName} {student.LastName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error linking parent {parentUserId} to student {studentId}");
                return ApiResponseDto<string>.ErrorResponse($"Error linking parent to student: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<string>> CheckParentStudentLinksAsync()
        {
            try
            {
                _logger.LogInformation("🔍 Checking parent-student links status...");
                
                var allParents = await _userRepository.GetByRoleAsync(UserRole.Parent);
                var approvedParents = allParents.Where(p => p.IsApproved).ToList();
                var allStudents = await _studentRepository.GetAllAsync();
                var approvedStudents = allStudents.Where(s => s.Status == StudentStatus.Approved).ToList();
                
                var result = new List<string>();
                
                result.Add($"Total approved parents: {approvedParents.Count}");
                result.Add($"Total approved students: {approvedStudents.Count}");
                
                foreach (var parent in approvedParents)
                {
                    var linkedStudents = await _studentRepository.GetByParentUserIdAsync(parent.Id);
                    result.Add($"Parent: {parent.FirstName} {parent.LastName} (ID: {parent.Id}, Email: {parent.Email}) - Linked students: {linkedStudents.Count()}");
                    
                    if (!linkedStudents.Any())
                    {
                        // Show potential matches
                        var potentialMatches = approvedStudents.Where(s => 
                            s.ParentUserId == null && 
                            (
                                (!string.IsNullOrEmpty(s.ParentEmail) && s.ParentEmail.Equals(parent.Email, StringComparison.OrdinalIgnoreCase)) ||
                                (!string.IsNullOrEmpty(s.ParentName) && 
                                 (s.ParentName.Contains(parent.FirstName, StringComparison.OrdinalIgnoreCase) || 
                                  s.ParentName.Contains(parent.LastName, StringComparison.OrdinalIgnoreCase)))
                            )).ToList();
                        
                        result.Add($"  Potential matches: {potentialMatches.Count}");
                        foreach (var match in potentialMatches)
                        {
                            result.Add($"    - {match.FirstName} {match.LastName} (ParentName: {match.ParentName}, ParentEmail: {match.ParentEmail})");
                        }
                    }
                }
                
                return ApiResponseDto<string>.SuccessResponse("", string.Join("\n", result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error checking parent-student links");
                return ApiResponseDto<string>.ErrorResponse($"Error checking links: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<string>> FixParentStudentLinksAsync()
        {
            try
            {
                _logger.LogInformation("🔧 Starting to fix parent-student links and payment records...");
                
                var allParents = await _userRepository.GetByRoleAsync(UserRole.Parent);
                var approvedParents = allParents.Where(p => p.IsApproved).ToList();
                
                int linksFixed = 0;
                int paymentRecordsCreated = 0;
                
                foreach (var parent in approvedParents)
                {
                    // Check if parent already has linked students
                    var linkedStudents = await _studentRepository.GetByParentUserIdAsync(parent.Id);
                    
                    if (!linkedStudents.Any())
                    {
                        // Try to find and link student
                        var allStudents = await _studentRepository.GetAllAsync();
                        var matchingStudent = allStudents.FirstOrDefault(s => 
                            s.Status == StudentStatus.Approved && 
                            s.ParentUserId == null && 
                            (
                                (!string.IsNullOrEmpty(s.ParentEmail) && s.ParentEmail.Equals(parent.Email, StringComparison.OrdinalIgnoreCase)) ||
                                (!string.IsNullOrEmpty(s.ParentName) && 
                                 (s.ParentName.Contains(parent.FirstName, StringComparison.OrdinalIgnoreCase) || 
                                  s.ParentName.Contains(parent.LastName, StringComparison.OrdinalIgnoreCase)))
                            ));
                        
                        if (matchingStudent != null)
                        {
                            matchingStudent.ParentUserId = parent.Id;
                            await _studentRepository.UpdateAsync(matchingStudent);
                            linkedStudents = new List<Student> { matchingStudent };
                            linksFixed++;
                            _logger.LogInformation($"✅ Linked parent {parent.FirstName} {parent.LastName} to student {matchingStudent.FirstName} {matchingStudent.LastName}");
                        }
                    }
                    
                    // Ensure payment records exist for all linked students
                    foreach (var student in linkedStudents)
                    {
                        var existingPayments = await _paymentRepository.GetByStudentIdAsync(student.Id);
                        if (!existingPayments.Any())
                        {
                            await EnsurePaymentRecordsExistAsync(student);
                            paymentRecordsCreated++;
                            _logger.LogInformation($"✅ Created payment records for student {student.FirstName} {student.LastName}");
                        }
                    }
                }
                
                var message = $"Fixed {linksFixed} parent-student links and created payment records for {paymentRecordsCreated} students";
                _logger.LogInformation($"🎉 {message}");
                
                return ApiResponseDto<string>.SuccessResponse("", message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error fixing parent-student links");
                return ApiResponseDto<string>.ErrorResponse($"Error fixing links: {ex.Message}");
            }
        }

        private async Task EnsurePaymentRecordsExistAsync(Student student)
        {
            try
            {
                // Check if payment records already exist
                var existingPayments = await _paymentRepository.GetByStudentIdAsync(student.Id);
                if (existingPayments.Any())
                {
                    _logger.LogInformation($"Payment records already exist for student {student.Id}");
                    return;
                }

                _logger.LogInformation($"Creating payment records for student {student.Id} ({student.FirstName} {student.LastName})");
                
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

                _logger.LogInformation($"✅ Created payment records for student {student.Id}: 20 monthly payments + {(student.UsesBusService ? "1 bus fee" : "no bus fee")}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to create payment records for student {student.Id}: {ex.Message}");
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