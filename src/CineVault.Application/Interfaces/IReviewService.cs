using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

using CineVault.Application.Services;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Операції прикладного сервісу для API. Єгор Садковий.
public interface IReviewService
{
    Task<ReviewResponse[]> GetAllAsync();
    Task<ReviewResponse?> GetByIdAsync(int id);
    Task<ReviewResponse[]?> GetByMovieAsync(int movieId, string? requestId, CancellationToken cancellationToken);
    Task<ReviewWriteResult> SaveAsync(int? id, ReviewRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
