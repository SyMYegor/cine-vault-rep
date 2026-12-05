using CineVault.Application.Omdb;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace CineVault.Application.Services;

// ЛР17, завдання 3. Прикладні операції через контракти доступу до даних. Єгор Садковий.
public sealed class MovieService(IMovieRepository repository, IMovieData data, IMapper mapper,
    ILogger<MovieService> logger, ICineVaultWriteGate writeGate, IMovieSearchCache searchCache,
    IMovieReviewsCache reviewsCache, IOmdbService omdbService) : IMovieService
{
    public Task<MovieDetailsResponse?> GetMovieDetailsAsync(int id, CancellationToken cancellationToken)
        => data.GetMovieDetailsAsync(id, cancellationToken);

    public Task<List<MovieStatisticDto>> GetAllStatisticsAsync(CancellationToken cancellationToken)
        => data.GetAllStatisticsAsync(cancellationToken);

    public Task<MovieDeletionStatus?> GetDeletionStatusAsync(int id, CancellationToken cancellationToken)
        => data.GetDeletionStatusAsync(id, cancellationToken);

    public Task<PagedResult<MovieResponse>> SearchAsync(MovieSearchRequest filter,
        string? requestId, CancellationToken cancellationToken)
        => searchCache.GetOrLoadAsync(filter, SearchCoreAsync, requestId, cancellationToken);

    private async Task<PagedResult<MovieResponse>> SearchCoreAsync(MovieSearchRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await data.SearchMoviesAsync(filter, cancellationToken);
        logger.LogInformation("Movie search: genre {Genre}, title {Title}, director {Director}, " +
            "years {YearFrom}-{YearTo}, minimum rating {MinRating}, page {Page}, size {PageSize}, total {Total}",
            filter.Genre, filter.Title, filter.Director, filter.YearFrom, filter.YearTo, filter.MinRating,
            result.Page, result.PageSize, result.Total);
        return result;
    }

    public async Task<MovieResponse[]> GetAllAsync()
        => mapper.Map<MovieResponse[]>(await repository.GetAll());

    public async Task<MovieOmdbResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var movie = await repository.GetById(id);
        if (movie is null)
            return null;

        var result = mapper.Map<MovieOmdbResponse>(mapper.Map<MovieResponse>(movie));
        try
        {
            var details = await omdbService.GetByIdOrTitleAsync(movie.Title, cancellationToken);
            result.Runtime = details?.Runtime;
            result.Awards = details?.Awards;
            result.ImdbRating = details?.ImdbRating;
            result.RottenTomatoesRating = details?.RottenTomatoesRating;
        }
        catch (OmdbUnavailableException)
        {
            // ЛР16, завдання 6. Збереження доступу до локального фільму при відмові OMDb. Єгор Садковий.
        }

        return result;
    }

    public async Task<List<OmdbMovieSearchResponse>> SearchOmdbAsync(string search, int? year,
        CancellationToken cancellationToken)
    {
        var matches = await omdbService.SearchAsync(search.Trim(), year, cancellationToken);
        var result = new List<OmdbMovieSearchResponse>();
        if (matches is null)
            return result;

        foreach (var item in matches.Search)
        {
            var details = string.IsNullOrEmpty(item.ImdbId)
                ? null
                : await omdbService.GetByIdOrTitleAsync(item.ImdbId, cancellationToken);
            result.Add(OmdbMovieSearchResponse.FromOmdb(item, details));
        }

        return result;
    }

    public async Task<int> CreateAsync(MovieRequest request)
    {
        var movie = mapper.Map<Movie>(request);
        await repository.Create(movie);
        return movie.Id;
    }

    public async Task<MovieResponse?> UpdateAsync(int id, MovieRequest request)
    {
        var movie = await repository.GetById(id);
        if (movie is null)
            return null;

        mapper.Map(request, movie);
        await repository.Update(movie);
        return mapper.Map<MovieResponse>(movie);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var movie = await repository.GetById(id);
            if (movie is null)
                return false;

            await repository.Delete(movie);
            return true;
        }, cancellationToken);

    // ЛР12, завдання 1. Збереження колекції фільмів. Єгор Садковий.
    public async Task<List<MovieCreatedResponse>> BulkCreateAsync(List<CreateMovieRequest> requests,
        CancellationToken cancellationToken)
    {
        var movies = mapper.Map<List<Movie>>(requests);
        await data.AddMoviesAsync(movies, cancellationToken);
        await data.SaveChangesAsync(cancellationToken);
        searchCache.Invalidate();
        logger.LogInformation("Bulk created {Count} movies", movies.Count);
        return mapper.Map<List<MovieCreatedResponse>>(movies);
    }

    // ЛР12, завдання 7. Масове видалення фільмів без відгуків. Єгор Садковий.
    public Task<BulkMovieDeleteResponse> BulkDeleteAsync(List<int> requestedIds, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var ids = requestedIds.Distinct().ToList();
            var movies = await data.FindMoviesAsync(ids, cancellationToken);
            var reviewedIds = await data.ReadReviewedMovieIdsAsync(ids, cancellationToken);
            var result = new BulkMovieDeleteResponse([], []);

            foreach (var id in ids)
            {
                if (movies.TryGetValue(id, out var movie) && !reviewedIds.Contains(id))
                {
                    data.RemoveMovie(movie);
                    result.DeletedIds.Add(id);
                    continue;
                }

                var message = movie is null ? "Movie not found" : "Movie has reviews";
                result.Warnings.Add(new MovieDeleteWarning(id, message));
                logger.LogWarning("Bulk delete skipped movie {MovieId}: {Reason}", id, message);
            }

            await data.SaveChangesAsync(cancellationToken);
            if (result.DeletedIds.Count > 0)
            {
                searchCache.Invalidate();
                await reviewsCache.InvalidateAsync(result.DeletedIds.ToArray());
            }
            logger.LogInformation("Bulk deleted {Count} movies; {WarningCount} warnings",
                result.DeletedIds.Count, result.Warnings.Count);
            return result;
        }, cancellationToken);
}
