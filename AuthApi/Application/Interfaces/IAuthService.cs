using AuthApi.Application.DTOs.Auth;
using AuthApi.Domain.Common;

namespace AuthApi.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<object?>> RegisterAsync(RegisterDto model);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto model);
    Task<ApiResponse<object?>> ChangePasswordAsync(string userId, ChangePasswordDto model);
}
