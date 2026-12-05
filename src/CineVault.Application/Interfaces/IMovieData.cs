using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Контракт залежності прикладного сервісу. Єгор Садковий.
public interface IMovieData : IChanges
{
    Task<MovieDetailsResponse?> GetMovieDetailsAsync(int id, CancellationToken cancellationToken);
    Task<List<MovieStatisticDto>> GetAllStatisticsAsync(CancellationToken cancellationToken);
    Task<MovieDeletionStatus?> GetDeletionStatusAsync(int id, CancellationToken cancellationToken);
    Task<PagedResult<MovieResponse>> SearchMoviesAsync(MovieSearchRequest filter, CancellationToken cancellationToken);
    Task<Dictionary<int, Movie>> FindMoviesAsync(List<int> ids, CancellationToken cancellationToken);
    Task<HashSet<int>> ReadReviewedMovieIdsAsync(List<int> ids, CancellationToken cancellationToken);
    Task AddMoviesAsync(List<Movie> movies, CancellationToken cancellationToken);
    void RemoveMovie(Movie movie);
}
