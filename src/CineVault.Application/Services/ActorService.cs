using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace CineVault.Application.Services;

// ЛР17, завдання 3. Прикладні операції через контракти доступу до даних. Єгор Садковий.
public sealed class ActorService(IActorData data, IMapper mapper, ICineVaultWriteGate writeGate) : IActorService
{
    public Task<PagedResult<ActorResponse>> ListAsync(ActorPageRequest filter, CancellationToken cancellationToken)
        => data.ListActorsAsync(filter, cancellationToken);

    public Task<ActorResponse?> GetAsync(int id, CancellationToken cancellationToken)
        => data.GetActorAsync(id, cancellationToken);

    public Task<List<ActorCreatedResponse>?> CreateManyAsync(IReadOnlyList<ActorRequest> requests,
        CancellationToken cancellationToken)
        => writeGate.RunAsync<List<ActorCreatedResponse>?>(async () =>
        {
            var movieIds = requests.SelectMany(request => request.MovieIds ?? []).Distinct().ToArray();
            if (!await data.MoviesExistAsync(movieIds, cancellationToken))
                return null;

            var actors = requests.Select(request =>
            {
                var item = mapper.Map<Actor>(request);
                foreach (var movieId in (request.MovieIds ?? []).Distinct())
                    item.MovieActors.Add(new MovieActor { MovieId = movieId });
                return item;
            }).ToList();

            data.AddActors(actors);
            await data.SaveChangesAsync(cancellationToken);
            return actors.Select(item => new ActorCreatedResponse(item.Id, item.FullName)).ToList();
        }, cancellationToken);

    public Task<(bool Found, bool MoviesExist)> UpdateAsync(int id, ActorRequest request,
        CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var item = await data.FindActorAsync(id, cancellationToken);
            if (item is null)
                return (false, true);

            if (request.MovieIds is not null)
            {
                var ids = request.MovieIds.Distinct().ToArray();
                if (!await data.MoviesExistAsync(ids, cancellationToken))
                    return (true, false);

                var existing = await data.ReadMovieLinksAsync(id, cancellationToken);
                foreach (var link in existing.Values)
                    link.IsDeleted = !ids.Contains(link.MovieId);
                foreach (var movieId in ids.Where(movieId => !existing.ContainsKey(movieId)))
                    item.MovieActors.Add(new MovieActor { MovieId = movieId });
            }

            mapper.Map(request, item);
            await data.SaveChangesAsync(cancellationToken);
            return (true, true);
        }, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var item = await data.FindActorAsync(id, cancellationToken);
            if (item is null)
                return false;

            data.RemoveActor(item);
            await data.SaveChangesAsync(cancellationToken);
            return true;
        }, cancellationToken);

}
