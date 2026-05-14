namespace AuthApi.Application.DTOs.Auth;

/// <summary>
/// DTO ответа при успешной авторизации.
/// Содержит JWT токен и информацию о пользователе.
/// </summary>
public class AuthResponseDto
{
    /// <summary>
    /// JWT токен для авторизации запросов
    /// </summary>
    public string JwtToken { get; set; } = string.Empty;

    /// <summary>
    /// Время истечения токена
    /// </summary>
    public DateTime Expiration { get; set; }

    /// <summary>
    /// Email пользователя
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Полное имя пользователя
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Список ролей пользователя
    /// </summary>
    public List<string> Roles { get; set; } = new();
}
