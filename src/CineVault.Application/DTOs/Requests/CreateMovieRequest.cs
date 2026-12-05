using System.ComponentModel.DataAnnotations;

namespace CineVault.Application.DTOs.Requests;

// ЛР12, завдання 1. Вхідна модель масового створення фільмів. Єгор Садковий.
public sealed class CreateMovieRequest
{
    [Required]
    [StringLength(200)]
    public required string Title { get; init; }
    [StringLength(2000)]
    public string? Description { get; init; }
    public DateOnly? ReleaseDate { get; init; }
    [StringLength(100)]
    public string? Genre { get; init; }
    [StringLength(160)]
    public string? Director { get; init; }
    [StringLength(200)]
    public string? OriginalTitle { get; init; }

    [Range(1, 1440)]
    public int? DurationMinutes { get; init; }
}
