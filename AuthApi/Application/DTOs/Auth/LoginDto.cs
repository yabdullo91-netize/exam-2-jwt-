using System.ComponentModel.DataAnnotations;

namespace AuthApi.Application.DTOs.Auth;

/// <summary>
/// DTO для авторизации пользователя.
/// Принимает email и пароль для генерации JWT токена.
/// </summary>
public class LoginDto
{
    /// <summary>
    /// Email пользователя
    /// </summary>
    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Неверный формат email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Пароль пользователя
    /// </summary>
    [Required(ErrorMessage = "Пароль обязателен")]
    public string Password { get; set; } = string.Empty;
}
