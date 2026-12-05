using System.ComponentModel.DataAnnotations;

namespace CineVault.Application.DTOs.Requests;

public sealed class ActorRequest
{
    [Required]
    [StringLength(160)]
    public string FullName { get; init; } = null!;
    public DateOnly? BirthDate { get; init; }
    [StringLength(2000)]
    public string? Biography { get; init; }
    public List<int>? MovieIds { get; init; }
}

public sealed class ActorPageRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 10;
}
