namespace CineVault.Application.DTOs.Responses;

// ЛР12, завдання 4. Дані коментаря у відповідях v3. Єгор Садковий.
public sealed class CommentResponse
{
    public int Id { get; init; }
    public string? Text { get; init; }
    public int Rating { get; init; }
    public int UserId { get; init; }
    public int ReviewId { get; init; }
    public DateTime CreatedAt { get; init; }
    // ЛР12, завдання 5. Кількість лайків у відповіді. Єгор Садковий.
    public int LikeCount { get; init; }
}
