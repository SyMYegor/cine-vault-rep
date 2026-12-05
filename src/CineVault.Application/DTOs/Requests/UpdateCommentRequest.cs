using System.ComponentModel.DataAnnotations;

namespace CineVault.Application.DTOs.Requests;

// ЛР12, завдання 4. Дані редагування тексту та рейтингу коментаря. Єгор Садковий.
public sealed class UpdateCommentRequest
{
    [Required]
    [Range(1, 10)]
    public int? Rating { get; init; }

    [StringLength(1000)]
    public string? Text { get; init; }
}
