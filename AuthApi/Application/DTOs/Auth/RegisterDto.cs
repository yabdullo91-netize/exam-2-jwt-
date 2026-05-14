using System.ComponentModel.DataAnnotations;

namespace AuthApi.Application.DTOs.Auth;

/// <summary>
/// DTO для регистрации нового пользователя.
/// Содержит все необходимые поля для создания аккаунта.
/// </summary>
public class RegisterDto
{
    /// <summary>
    /// Полное имя пользователя
    /// </summary>
    [Required(ErrorMessage = "Имя обязательно")]
    [StringLength(200, ErrorMessage = "Имя не должно превышать 200 символов")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Email пользователя (используется как логин)
    /// </summary>
    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Неверный формат email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Пароль (минимум 6 символов)
    /// </summary>
    [Required(ErrorMessage = "Пароль обязателен")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Пароль должен быть от 4 до 100 символов")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Подтверждение пароля
    /// </summary>
    [Required(ErrorMessage = "Подтверждение пароля обязательно")]
    [Compare("Password", ErrorMessage = "Пароли не совпадают")]
    public string ConfirmPassword { get; set; } = string.Empty;

    /// <summary>
    /// Роль пользователя (Admin, Manager, User). По умолчанию — User.
    /// </summary>
    public string? Role { get; set; }
}
