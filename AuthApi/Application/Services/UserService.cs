using AuthApi.Application.DTOs.Auth;
using AuthApi.Application.DTOs.Users;
using AuthApi.Application.Interfaces;
using AuthApi.Domain.Common;
using AuthApi.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Application.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<ApiResponse<List<UserDto>>> GetAllAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var userDtos = new List<UserDto>();
        foreach (var user in users)
        {
            userDtos.Add(new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                UserName = user.UserName!,
                CreatedAt = user.CreatedAt,
                Roles = (await _userManager.GetRolesAsync(user)).ToList()
            });
        }
        return ApiResponse<List<UserDto>>.SuccessResponse(userDtos);
    }

    public async Task<ApiResponse<UserDto>> GetByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return ApiResponse<UserDto>.ErrorResponse("User not found");

        var userDto = new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email!,
            UserName = user.UserName!,
            CreatedAt = user.CreatedAt,
            Roles = (await _userManager.GetRolesAsync(user)).ToList()
        };
        return ApiResponse<UserDto>.SuccessResponse(userDto);
    }

    public async Task<ApiResponse<object?>> CreateAsync(RegisterDto model)
    {
        var user = new ApplicationUser { UserName = model.Email, Email = model.Email, FullName = model.FullName };
        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
            return ApiResponse<object?>.ErrorResponse("Creation failed", result.Errors.Select(e => e.Description).ToList());

        var role = "User";
        if (!string.IsNullOrEmpty(model.Role) && await _roleManager.RoleExistsAsync(model.Role))
            role = model.Role;

        await _userManager.AddToRoleAsync(user, role);
        return ApiResponse<object?>.SuccessResponse(null, "User created successfully");
    }

    public async Task<ApiResponse<object?>> UpdateAsync(string id, UpdateUserDto model)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return ApiResponse<object?>.ErrorResponse("User not found");

        user.Email = model.Email;
        user.UserName = model.Email;
        user.FullName = model.FullName;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return ApiResponse<object?>.ErrorResponse("Update failed", result.Errors.Select(e => e.Description).ToList());

        if (!string.IsNullOrEmpty(model.Role) && await _roleManager.RoleExistsAsync(model.Role))
        {
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, model.Role);
        }

        return ApiResponse<object?>.SuccessResponse(null, "User updated successfully");
    }

    public async Task<ApiResponse<object?>> DeleteAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return ApiResponse<object?>.ErrorResponse("User not found");

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return ApiResponse<object?>.ErrorResponse("Delete failed", result.Errors.Select(e => e.Description).ToList());

        return ApiResponse<object?>.SuccessResponse(null, "User deleted successfully");
    }
}
