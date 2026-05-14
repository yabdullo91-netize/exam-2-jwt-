using AuthApi.Application.DTOs.Auth;
using AuthApi.Application.DTOs.Users;
using AuthApi.Domain.Common;

namespace AuthApi.Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<List<UserDto>>> GetAllAsync();
    Task<ApiResponse<UserDto>> GetByIdAsync(string id);
    Task<ApiResponse<object?>> CreateAsync(RegisterDto model);
    Task<ApiResponse<object?>> UpdateAsync(string id, UpdateUserDto model);
    Task<ApiResponse<object?>> DeleteAsync(string id);
}
