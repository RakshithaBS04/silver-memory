using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using SchoolFeeManagementAPI.DTOs.Auth;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SchoolFeeManagementAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IStudentRepository studentRepository, 
                          IEmailService emailService, ISmsService smsService, IMapper mapper, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _studentRepository = studentRepository;
            _emailService = emailService;
            _smsService = smsService;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<ApiResponseDto<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
                return ApiResponseDto<LoginResponseDto>.ErrorResponse("User not found");
                
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return ApiResponseDto<LoginResponseDto>.ErrorResponse("Password is incorrect");

            if (!user.IsApproved)
                return ApiResponseDto<LoginResponseDto>.ErrorResponse("Account pending approval");

            var userDto = _mapper.Map<UserDto>(user);
            var token = await GenerateJwtTokenAsync(userDto);
            var expiresAt = DateTime.UtcNow.AddHours(24);

            var response = new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = userDto
            };

            return ApiResponseDto<LoginResponseDto>.SuccessResponse(response, "Login successful");
        }

        public async Task<ApiResponseDto<string>> RegisterAsync(RegisterRequestDto request)
        {
            if (await _userRepository.EmailExistsAsync(request.Email))
                return ApiResponseDto<string>.ErrorResponse("Email already exists");

            var user = _mapper.Map<User>(request);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            user.IsApproved = request.Role == UserRole.Admin;
            
            if (user.Role == UserRole.Staff)
                user.ClassSectionId = null;
            
            if (user.Role == UserRole.Parent)
            {
                if (string.IsNullOrEmpty(request.StudentId))
                    return ApiResponseDto<string>.ErrorResponse("Student ID is required for parent registration");
                
                // Validate StudentId exists
                var student = await _studentRepository.GetByStudentIdAsync(request.StudentId);
                if (student == null)
                    return ApiResponseDto<string>.ErrorResponse("Invalid Student ID");
              
                student.UsesBusService = request.UsesBusService;
                student.DistanceFromSchool = request.UsesBusService ? request.DistanceFromSchool : 0;
                await _studentRepository.UpdateAsync(student);
         
                user.TempStudentId = request.StudentId;
            }

            await _userRepository.AddAsync(user);
            return ApiResponseDto<string>.SuccessResponse("", "Registration successful. Awaiting approval.");
        }



        public async Task<string> GenerateJwtTokenAsync(UserDto user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"]!);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("FirstName", user.FirstName),
                new Claim("LastName", user.LastName)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(24),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var jwtSettings = _configuration.GetSection("JwtSettings");
                var secretKey = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"]!);

                var tokenHandler = new JwtSecurityTokenHandler();
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(secretKey),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwtSettings["Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}