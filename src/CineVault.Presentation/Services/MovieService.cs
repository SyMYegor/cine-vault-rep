using CineVault.Infrastructure.Caching;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using Mapster;
using MapsterMapper;
using CineVault.API.Common.Responses;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

public sealed class MovieService(CineVaultDbContext context, IMapper mapper, ILogger<MovieService> logger,
    CineVaultWriteGate writeGate, MovieSearchCache searchCache, MovieReviewsCache reviewsCache)
{
    // ЛР13, завдання 13. Скомпільований запит деталей із вибіркою лише потрібних полів. Єгор Садковий.
    private static readonly Func<CineVaultDbContext, int, CancellationToken, Task<MovieDetailsResponse?>> ReadDetails =
        EF.CompileAsyncQuery((CineVaultDbContext context, int id, CancellationToken cancellationToken) =>
            context.Movies.AsNoTracking().Where(movie => movie.Id == id)
            .Select(movie => new MovieDetailsResponse(
                movie.Id, movie.Title, movie.Description, movie.ReleaseDate, movie.Genre, movie.Director,
                movie.OriginalTitle, movie.DurationMinutes,
                movie.Reviews.Average(review => (double?)review.Rating) ?? 0, movie.Reviews.Count,
                movie.Reviews.OrderByDescending(review => review.CreatedAt).ThenByDescending(review => review.Id)
                    .Take(5).Select(review => new RecentMovieReview(review.Id, review.Rating, review.Comment,
                        review.CreatedAt, review.UserId, review.User!.Username)).ToList())).FirstOrDefault());

    public Task<MovieDetailsResponse?> GetMovieDetailsAsync(int id, CancellationToken cancellationToken)
        => ReadDetails(context, id, cancellationToken);

    // ЛР15, завдання 1. Читання збереженої статистики через Mapster. Єгор Садковий.
    public Task<List<MovieStatisticDto>> GetAllStatisticsAsync(CancellationToken cancellationToken)
        => context.MovieStatistics.AsNoTracking().OrderBy(item => item.MovieId)
            .ProjectToType<MovieStatisticDto>(mapper.Config)
            .ToListAsync(cancellationToken);

    // ЛР13, завдання 10. Діагностика збереженого запису після видалення. Єгор Садковий.
    public Task<MovieDeletionStatus?> GetDeletionStatusAsync(int id, CancellationToken cancellationToken)
        => context.Movies.IgnoreQueryFilters().AsNoTracking().Where(movie => movie.Id == id)
            .Select(movie => new MovieDeletionStatus(movie.Id, movie.IsDeleted))
            .FirstOrDefaultAsync(cancellationToken);

    // ЛР12, завдання 3. Пошук фільмів за поєднанням критеріїв. Єгор Садковий.
    public async Task<PagedResult<MovieResponse>> SearchAsync(MovieSearchRequest filter,
        CancellationToken cancellationToken)
    {
        var query = context.Movies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Text))
        {
            var text = filter.Text.Trim();
            query = query.Where(movie => movie.Title.Contains(text)
                || (movie.Description != null && movie.Description.Contains(text))
                || (movie.Director != null && movie.Director.Contains(text)));
        }
        if (filter.ReleaseFrom is { } from)
            query = query.Where(movie => movie.ReleaseDate >= from);
        if (filter.ReleaseTo is { } to)
            query = query.Where(movie => movie.ReleaseDate <= to);
        if (!string.IsNullOrWhiteSpace(filter.Genre))
            query = query.Where(movie => movie.Genre != null && movie.Genre.Contains(filter.Genre));
        if (!string.IsNullOrWhiteSpace(filter.Title))
            query = query.Where(movie => movie.Title.Contains(filter.Title));
        if (!string.IsNullOrWhiteSpace(filter.Director))
            query = query.Where(movie => movie.Director != null && movie.Director.Contains(filter.Director));
        if (filter.YearFrom is { } yearFrom)
            query = query.Where(movie => movie.ReleaseDate.HasValue && movie.ReleaseDate.Value.Year >= yearFrom);
        if (filter.YearTo is { } yearTo)
            query = query.Where(movie => movie.ReleaseDate.HasValue && movie.ReleaseDate.Value.Year <= yearTo);
        if (filter.MinRating is { } minimum)
            query = query.Where(movie => (movie.Reviews.Average(review => (double?)review.Rating) ?? 0) >= minimum);

        // ЛР13, завдання 13. Агрегати в SQL без завантаження всіх відгуків. Єгор Садковий.
        var projected = query.OrderBy(movie => movie.Title).ThenBy(movie => movie.Id)
            .Select(movie => new MovieResponse
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                Genre = movie.Genre,
                Director = movie.Director,
                ReleaseDate = movie.ReleaseDate,
                OriginalTitle = movie.OriginalTitle,
                DurationMinutes = movie.DurationMinutes,
                AverageRating = movie.Reviews.Average(review => (double?)review.Rating) ?? 0,
                ReviewCount = movie.Reviews.Count
            });
        var result = await PagedQuery.ReadAsync(projected,
            filter.Page, filter.PageSize, items => items, cancellationToken);
        logger.LogInformation("Movie search: genre {Genre}, title {Title}, director {Director}, " +
            "years {YearFrom}-{YearTo}, minimum rating {MinRating}, page {Page}, size {PageSize}, total {Total}",
            filter.Genre, filter.Title, filter.Director, filter.YearFrom, filter.YearTo, filter.MinRating,
            result.Page, result.PageSize, result.Total);
        return result;
    }

    // ЛР12, завдання 1. Збереження колекції фільмів через EF Core. Єгор Садковий.
    public async Task<List<MovieCreatedResponse>> BulkCreateAsync(List<CreateMovieRequest> requests,
        CancellationToken cancellationToken)
    {
        var movies = mapper.Map<List<Movie>>(requests);
        await context.Movies.AddRangeAsync(movies, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        searchCache.Invalidate();
        logger.LogInformation("Bulk created {Count} movies", movies.Count);
        return mapper.Map<List<MovieCreatedResponse>>(movies);
    }

    // ЛР12, завдання 7. Масове видалення фільмів без відгуків. Єгор Садковий.
    public Task<BulkMovieDeleteResponse> BulkDeleteAsync(List<int> requestedIds, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var ids = requestedIds.Distinct().ToList();
            var movies = await context.Movies.Where(movie => ids.Contains(movie.Id))
                .ToDictionaryAsync(movie => movie.Id, cancellationToken);
            var reviewedIds = (await context.Reviews.Where(review => ids.Contains(review.MovieId))
                .Select(review => review.MovieId).Distinct().ToListAsync(cancellationToken)).ToHashSet();
            var result = new BulkMovieDeleteResponse([], []);

            foreach (var id in ids)
            {
                if (movies.TryGetValue(id, out var movie) && !reviewedIds.Contains(id))
                {
                    context.Movies.Remove(movie);
                    result.DeletedIds.Add(id);
                    continue;
                }

                var message = movie is null ? "Movie not found" : "Movie has reviews";
                result.Warnings.Add(new MovieDeleteWarning(id, message));
                logger.LogWarning("Bulk delete skipped movie {MovieId}: {Reason}", id, message);
            }

            await context.SaveChangesAsync(cancellationToken);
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
