using System.ComponentModel.DataAnnotations;

namespace CineVault.Application.DTOs.Requests;

// ЛР12, завдання 2. Фільтри, сортування та сторінка пошуку користувачів. Єгор Садковий.
public sealed class UserSearchRequest
{
    public string? Username { get; init; }
    public string? Email { get; init; }
    public DateTimeOffset? CreatedAfter { get; init; }

    [RegularExpression("username|email")]
    public string SortBy { get; init; } = "username";

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, int.MaxValue)]
    public int PageSize { get; init; } = 10;
}
