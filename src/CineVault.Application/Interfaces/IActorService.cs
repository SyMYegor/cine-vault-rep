using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

using CineVault.Application.Services;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Операції прикладного сервісу для API. Єгор Садковий.
public interface IActorService
{
    Task<PagedResult<ActorResponse>> ListAsync(ActorPageRequest filter, CancellationToken cancellationToken);
    Task<ActorResponse?> GetAsync(int id, CancellationToken cancellationToken);
    Task<List<ActorCreatedResponse>?> CreateManyAsync(IReadOnlyList<ActorRequest> requests, CancellationToken cancellationToken);
    Task<(bool Found, bool MoviesExist)> UpdateAsync(int id, ActorRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
