using System.ComponentModel.DataAnnotations;

namespace CineVault.API.Controllers.Requests;

// ЛР12, завдання 3. Комбіновані фільтри пошуку фільмів. Єгор Садковий.
public sealed class MovieSearchRequest : IValidatableObject
{
    public string? Text { get; init; }
    public DateOnly? ReleaseFrom { get; init; }
    public DateOnly? ReleaseTo { get; init; }
    public string? Genre { get; init; }
    public string? Title { get; init; }
    public string? Director { get; init; }

    [Range(1, 9999)]
    public int? YearFrom { get; init; }

    [Range(1, 9999)]
    public int? YearTo { get; init; }

    [Range(0, 10)]
    public double? MinRating { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, int.MaxValue)]
    public int PageSize { get; init; } = 10;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReleaseFrom > ReleaseTo)
            yield return new ValidationResult("releaseFrom must be no later than releaseTo",
                [nameof(ReleaseFrom), nameof(ReleaseTo)]);
        if (YearFrom > YearTo)
            yield return new ValidationResult("yearFrom must be no later than yearTo", [nameof(YearFrom), nameof(YearTo)]);
    }
}
