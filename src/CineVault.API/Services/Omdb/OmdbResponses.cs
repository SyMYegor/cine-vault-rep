using System.Text.Json.Serialization;

namespace CineVault.API.Services.Omdb;

// ЛР16, завдання 4. Моделі JSON, який повертає OMDb. Єгор Садковий.
public abstract class OmdbResponse
{
    public string? Response { get; init; }
    public string? Error { get; init; }
}

public sealed class OmdbMovieResponse : OmdbResponse
{
    public string? Title { get; init; }
    public string? Year { get; init; }
    public string? Rated { get; init; }
    public string? Released { get; init; }
    public string? Runtime { get; init; }
    public string? Genre { get; init; }
    public string? Director { get; init; }
    public string? Writer { get; init; }
    public string? Actors { get; init; }
    public string? Plot { get; init; }
    public string? Awards { get; init; }
    [JsonPropertyName("imdbRating")]
    public string? ImdbRating { get; init; }
    public List<OmdbRating>? Ratings { get; init; }

    [JsonIgnore]
    public string? RottenTomatoesRating => Ratings?
        .FirstOrDefault(rating => rating.Source == "Rotten Tomatoes")?.Value;
}

public sealed record OmdbRating(string? Source, string? Value);

public sealed class OmdbSearchResponse : OmdbResponse
{
    public List<OmdbSearchItem> Search { get; init; } = [];
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int TotalResults { get; init; }
}

public sealed class OmdbSearchItem
{
    public string? Title { get; init; }
    public string? Year { get; init; }
    [JsonPropertyName("imdbID")]
    public string? ImdbId { get; init; }
    public string? Type { get; init; }
    public string? Poster { get; init; }
}
