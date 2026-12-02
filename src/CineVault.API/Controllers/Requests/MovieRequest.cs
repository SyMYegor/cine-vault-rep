using CineVault.API.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace CineVault.API.Controllers.Requests;

public sealed class MovieRequest
{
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

    public Movie ToEntity()
    {
        return new Movie
        {
            Title = Title,
            Description = Description,
            ReleaseDate = ReleaseDate,
            Genre = Genre,
            Director = Director,
            OriginalTitle = OriginalTitle,
            DurationMinutes = DurationMinutes
        };
    }

    public void ApplyTo(Movie movie)
    {
        movie.Title = Title;
        movie.Description = Description;
        movie.ReleaseDate = ReleaseDate;
        movie.Genre = Genre;
        movie.Director = Director;
        movie.OriginalTitle = OriginalTitle;
        movie.DurationMinutes = DurationMinutes;
    }
}