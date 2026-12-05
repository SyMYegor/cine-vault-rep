using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.Persistence;

internal sealed partial class CineVaultStore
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
    public async Task<PagedResult<MovieResponse>> SearchMoviesAsync(MovieSearchRequest filter,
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
        return await PagedQuery.ReadAsync(projected,
            filter.Page, filter.PageSize, items => items, cancellationToken);
    }

    public Task<Dictionary<int, Movie>> FindMoviesAsync(List<int> ids, CancellationToken cancellationToken)
        => context.Movies.Where(movie => ids.Contains(movie.Id)).ToDictionaryAsync(movie => movie.Id, cancellationToken);

    public async Task<HashSet<int>> ReadReviewedMovieIdsAsync(List<int> ids, CancellationToken cancellationToken)
        => (await context.Reviews.Where(review => ids.Contains(review.MovieId))
            .Select(review => review.MovieId).Distinct().ToListAsync(cancellationToken)).ToHashSet();

    public Task AddMoviesAsync(List<Movie> movies, CancellationToken cancellationToken)
        => context.Movies.AddRangeAsync(movies, cancellationToken);

    public void RemoveMovie(Movie movie) => context.Movies.Remove(movie);
}
