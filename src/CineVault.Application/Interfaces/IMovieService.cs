using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

using CineVault.Application.Services;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Операції прикладного сервісу для API. Єгор Садковий.
public interface IMovieService
{
    Task<MovieResponse[]> GetAllAsync();
    Task<MovieOmdbResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<MovieDetailsResponse?> GetMovieDetailsAsync(int id, CancellationToken cancellationToken);
    Task<List<MovieStatisticDto>> GetAllStatisticsAsync(CancellationToken cancellationToken);
    Task<MovieDeletionStatus?> GetDeletionStatusAsync(int id, CancellationToken cancellationToken);
    Task<PagedResult<MovieResponse>> SearchAsync(MovieSearchRequest filter, string? requestId, CancellationToken cancellationToken);
    Task<List<OmdbMovieSearchResponse>> SearchOmdbAsync(string search, int? year, CancellationToken cancellationToken);
    Task<int> CreateAsync(MovieRequest request);
    Task<MovieResponse?> UpdateAsync(int id, MovieRequest request);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<List<MovieCreatedResponse>> BulkCreateAsync(List<CreateMovieRequest> requests, CancellationToken cancellationToken);
    Task<BulkMovieDeleteResponse> BulkDeleteAsync(List<int> requestedIds, CancellationToken cancellationToken);
}
