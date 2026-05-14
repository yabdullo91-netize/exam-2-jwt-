namespace AuthApi.Application.DTOs.Users;

/// <summary>
/// DTO для отображения информации о пользователе.
/// Используется в ответах UsersController.
/// </summary>
public class UserDto
{
    /// <summary>
    /// Уникальный идентификатор пользователя
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Полное имя
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Email
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Имя пользователя (UserName)
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Список ролей пользователя
    /// </summary>
    public List<string> Roles { get; set; } = new();

    /// <summary>
    /// Дата регистрации
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
