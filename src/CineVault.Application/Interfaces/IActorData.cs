using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Контракт залежності прикладного сервісу. Єгор Садковий.
public interface IActorData : IChanges
{
    Task<PagedResult<ActorResponse>> ListActorsAsync(ActorPageRequest filter, CancellationToken cancellationToken);
    Task<ActorResponse?> GetActorAsync(int id, CancellationToken cancellationToken);
    Task<Actor?> FindActorAsync(int id, CancellationToken cancellationToken);
    Task<Dictionary<int, MovieActor>> ReadMovieLinksAsync(int actorId, CancellationToken cancellationToken);
    Task<bool> MoviesExistAsync(int[] ids, CancellationToken cancellationToken);
    void AddActors(List<Actor> actors);
    void RemoveActor(Actor actor);
}
