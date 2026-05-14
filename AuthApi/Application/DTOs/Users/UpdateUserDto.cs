using System.ComponentModel.DataAnnotations;

namespace AuthApi.Application.DTOs.Users;

public class UpdateUserDto
{
    [Required(ErrorMessage = "Имя обязательно")]
    [StringLength(200, ErrorMessage = "Имя не должно превышать 200 символов")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Неверный формат email")]
    public string Email { get; set; } = string.Empty;

    public string? Role { get; set; }
}
