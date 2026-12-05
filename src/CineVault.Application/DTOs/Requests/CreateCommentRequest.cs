using System.ComponentModel.DataAnnotations;

namespace CineVault.Application.DTOs.Requests;

// ЛР12, завдання 4. Дані створення коментаря з обов’язковим рейтингом. Єгор Садковий.
public sealed class CreateCommentRequest
{
    [Range(1, int.MaxValue)]
    public int UserId { get; init; }

    [Range(1, int.MaxValue)]
    public int ReviewId { get; init; }

    [Required]
    [Range(1, 10)]
    public int? Rating { get; init; }

    [StringLength(1000)]
    public string? Text { get; init; }
}
