using CineVault.API.Services.Omdb;

namespace CineVault.API.Controllers.Responses;

// ЛР16, завдання 7. Деталі збігу, знайденого через OMDb By Search. Єгор Садковий.
public sealed record OmdbMovieSearchResponse(string? Title, string? ReleaseYear, string? Rated,
    string? Released, string? Runtime, string? Genre, string? Director, string? Writer, string? Actors,
    string? Description, string? Awards, string? ImdbRating, string? RottenTomatoesRating)
{
    internal static OmdbMovieSearchResponse FromOmdb(OmdbSearchItem item, OmdbMovieResponse? details)
        => new(details?.Title ?? item.Title, details?.Year ?? item.Year, details?.Rated,
            details?.Released, details?.Runtime, details?.Genre, details?.Director, details?.Writer,
            details?.Actors, details?.Plot, details?.Awards, details?.ImdbRating, details?.RottenTomatoesRating);
}
