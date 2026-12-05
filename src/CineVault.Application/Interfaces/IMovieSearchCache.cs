using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Контракт залежності прикладного сервісу. Єгор Садковий.
public interface IMovieSearchCache
{
    Task<PagedResult<MovieResponse>> GetOrLoadAsync(MovieSearchRequest filter,
        Func<MovieSearchRequest, CancellationToken, Task<PagedResult<MovieResponse>>> load,
        string? requestId, CancellationToken cancellationToken);

    void Invalidate();
}
