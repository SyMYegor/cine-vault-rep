using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Entities;
using MapsterMapper;
using CineVault.API.Common.Responses;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

public sealed class MovieService(CineVaultDbContext context, IMapper mapper, ILogger<MovieService> logger)
{
    // ЛР12, завдання 3. Пошук фільмів за поєднанням критеріїв. Єгор Садковий.
    public async Task<PagedResult<MovieResponse>> SearchAsync(MovieSearchRequest filter,
        CancellationToken cancellationToken)
    {
        var query = context.Movies.AsNoTracking();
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

        var sorted = query.Include(movie => movie.Reviews).OrderBy(movie => movie.Title).ThenBy(movie => movie.Id);
        var result = await PagedResult<MovieResponse>.ReadAsync(sorted,
            filter.Page, filter.PageSize, mapper.Map<List<MovieResponse>>, cancellationToken);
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
        logger.LogInformation("Bulk created {Count} movies", movies.Count);
        return mapper.Map<List<MovieCreatedResponse>>(movies);
    }
}
