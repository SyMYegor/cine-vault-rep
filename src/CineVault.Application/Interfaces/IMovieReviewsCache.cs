using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Контракт залежності прикладного сервісу. Єгор Садковий.
public interface IMovieReviewsCache
{
    Task<ReviewResponse[]?> GetOrLoadAsync(int movieId, Func<int, CancellationToken, Task<ReviewResponse[]?>> load,
        string? requestId, CancellationToken cancellationToken);

    Task InvalidateAsync(params int[] movieIds);
}
