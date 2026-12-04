namespace CineVault.API.Services.Omdb;

public interface IOmdbService
{
    Task<OmdbMovieResponse?> GetByIdOrTitleAsync(string idOrTitle, CancellationToken cancellationToken = default);
    Task<OmdbSearchResponse?> SearchAsync(string search, int? year = null,
        CancellationToken cancellationToken = default);
}
