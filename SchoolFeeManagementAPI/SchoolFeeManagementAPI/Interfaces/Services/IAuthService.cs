using SchoolFeeManagementAPI.DTOs.Auth;
using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ApiResponseDto<LoginResponseDto>> LoginAsync(LoginRequestDto request);
        Task<ApiResponseDto<string>> RegisterAsync(RegisterRequestDto request);
        Task<string> GenerateJwtTokenAsync(UserDto user);
        Task<bool> ValidateTokenAsync(string token);
    }
}