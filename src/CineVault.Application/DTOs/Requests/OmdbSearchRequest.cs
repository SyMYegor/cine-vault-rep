using System.ComponentModel.DataAnnotations;

namespace CineVault.Application.DTOs.Requests;

// ЛР16, завдання 7. Параметри s та y для пошуку через OMDb. Єгор Садковий.
public class OmdbSearchRequest : IValidatableObject
{
    [Required]
    [MinLength(3)]
    public virtual string? SearchFilter { get; set; }

    public virtual int? YearOfRelease { get; set; }

    public string? RequestId { get; set; }
    public string? ClientName { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SearchFilter?.Trim().Length < 3)
            yield return new ValidationResult("Search filter must contain at least three characters.",
                [nameof(SearchFilter)]);

        var currentYear = DateTime.UtcNow.Year;
        if (YearOfRelease is int year && (year <= 1900 || year > currentYear))
            yield return new ValidationResult($"Release year must be between 1901 and {currentYear}.",
                [nameof(YearOfRelease)]);
    }
}
