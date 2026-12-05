namespace CineVault.Application.DTOs.Responses;

// ЛР12, завдання 2. Поля користувача в результатах пошуку. Єгор Садковий.
public sealed class UserSearchResponse
{
    public int Id { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    public DateTime CreatedAt { get; init; }
}
