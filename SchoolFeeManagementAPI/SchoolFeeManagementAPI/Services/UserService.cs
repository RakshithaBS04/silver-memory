using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Auth;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, IStudentRepository studentRepository, IEmailService emailService, ISmsService smsService, 
                          IMapper mapper, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _studentRepository = studentRepository;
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
                _logger.LogInformation($"Approving parent {user.Id} - TempStudentId: '{user.TempStudentId}'");
                
                if (!string.IsNullOrEmpty(user.TempStudentId))
                {
                    try
                    {
                        var student = await _studentRepository.GetByStudentIdAsync(user.TempStudentId);
                        if (student != null)
                        {
                            student.ParentUserId = user.Id;
                            await _studentRepository.UpdateAsync(student);
                            _logger.LogInformation($"Successfully linked parent {user.Id} to student {student.Id} (StudentId: {user.TempStudentId})");
                            
                            // Clear the temp student ID
                            user.TempStudentId = null;
                        }
                        else
                        {
                            _logger.LogWarning($"Student with ID {user.TempStudentId} not found for parent {user.Id}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Failed to link parent {user.Id} to student {user.TempStudentId}");
                    }
                }
                else
                {
                    _logger.LogWarning($"Parent {user.Id} has no TempStudentId to link");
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
                
                // Send SMS notification
                if (!string.IsNullOrEmpty(user.PhoneNumber))
                {
                    _logger.LogInformation($"Sending approval SMS to {user.PhoneNumber} for user {user.Id}");
                    var smsResult = await _smsService.SendSmsAsync(user.PhoneNumber, smsMessage);
                    
                    if (smsResult)
                    {
                        _logger.LogInformation($"SMS sent successfully to {user.PhoneNumber}");
                    }
                    else
                    {
                        _logger.LogWarning($"Failed to send SMS to {user.PhoneNumber}");
                    }
                }
                
                // Send Email notification
                _logger.LogInformation($"Sending approval email to {user.Email} for user {user.Id}");
                var emailResult = await _emailService.SendEmailAsync(user.Email, emailSubject, emailMessage);
                
                if (emailResult)
                {
                    _logger.LogInformation($"Email sent successfully to {user.Email}");
                }
                else
                {
                    _logger.LogWarning($"Failed to send email to {user.Email}");
                }
            }

            return ApiResponseDto<string>.SuccessResponse("", $"User {(request.IsApproved ? "approved" : "rejected")} successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<PendingUserDto>>> GetPendingApprovalsAsync()
        {
            var pendingUsers = await _userRepository.GetPendingApprovalsAsync();
            var userDtos = _mapper.Map<List<PendingUserDto>>(pendingUsers);
            return ApiResponseDto<IEnumerable<PendingUserDto>>.SuccessResponse(userDtos);
        }
    }
}