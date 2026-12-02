using System.ComponentModel.DataAnnotations;

namespace CineVault.API.Controllers.Requests;

// ЛР12, завдання 1. Вхідна модель масового створення фільмів. Єгор Садковий.
public sealed class CreateMovieRequest
{
    [Required]
    public required string Title { get; init; }
    public string? Description { get; init; }
    public DateOnly? ReleaseDate { get; init; }
    public string? Genre { get; init; }
    public string? Director { get; init; }
    public string? OriginalTitle { get; init; }

    [Range(1, 1440)]
    public int? DurationMinutes { get; init; }
}
