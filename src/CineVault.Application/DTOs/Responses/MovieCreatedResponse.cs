namespace CineVault.Application.DTOs.Responses;

// ЛР12, завдання 1. Ідентифікатор і назва створеного фільму. Єгор Садковий.
public sealed class MovieCreatedResponse
{
    public int Id { get; init; }
    public required string Title { get; init; }
}
