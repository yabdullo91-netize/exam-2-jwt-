using AuthApi.Application.DTOs.Auth;
using AuthApi.Application.Interfaces;
using AuthApi.Domain.Common;
using AuthApi.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AuthApi.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<ApiResponse<object?>> RegisterAsync(RegisterDto model)
    {
        var user = new ApplicationUser { UserName = model.Email, Email = model.Email, FullName = model.FullName };
        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
            return ApiResponse<object?>.ErrorResponse("Registration failed", result.Errors.Select(e => e.Description).ToList());

        var role = UserRoles.User;
        if (!string.IsNullOrEmpty(model.Role) && await _roleManager.RoleExistsAsync(model.Role))
            role = model.Role;

        await _userManager.AddToRoleAsync(user, role);
        return ApiResponse<object?>.SuccessResponse(null, "User registered successfully");
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            return ApiResponse<AuthResponseDto>.ErrorResponse("Invalid credentials");

        var roles = await _userManager.GetRolesAsync(user);
        var result = _jwtTokenGenerator.GenerateToken(user, roles);

        return ApiResponse<AuthResponseDto>.SuccessResponse(new AuthResponseDto
        {
            JwtToken = result.Token,
            Expiration = result.Expiration,
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles.ToList()
        }, "Login successful");
    }

    public async Task<ApiResponse<object?>> ChangePasswordAsync(string userId, ChangePasswordDto model)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return ApiResponse<object?>.ErrorResponse("User not found");

        var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
        if (!result.Succeeded)
            return ApiResponse<object?>.ErrorResponse("Change password failed", result.Errors.Select(e => e.Description).ToList());

        return ApiResponse<object?>.SuccessResponse(null, "Password changed successfully");
    }
}
