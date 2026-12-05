namespace CineVault.Application.DTOs.Responses;

// ЛР16, завдання 6. Поля OMDb у відповіді GetById v3. Єгор Садковий.
public sealed class MovieOmdbResponse : MovieResponse
{
    public string? Runtime { get; set; }
    public string? Awards { get; set; }
    public string? ImdbRating { get; set; }
    public string? RottenTomatoesRating { get; set; }
}
