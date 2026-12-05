using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

using CineVault.Application.Services;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Операції прикладного сервісу для API. Єгор Садковий.
public interface ICommentService
{
    Task<List<Comment>> GetAllAsync(CancellationToken cancellationToken);
    Task<Comment?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Comment?> CreateAsync(CreateCommentRequest request, CancellationToken cancellationToken);
    Task<Comment?> UpdateAsync(int id, UpdateCommentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<(int? Id, bool Created)> LikeAsync(int commentId, int userId, CancellationToken cancellationToken);
}
