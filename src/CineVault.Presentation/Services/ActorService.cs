using CineVault.Infrastructure.Caching;
using CineVault.API.Common.Responses;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

// ЛР13, завдання 5. CRUD та масове створення акторів. Єгор Садковий.
public sealed class ActorService(CineVaultDbContext context, IMapper mapper, CineVaultWriteGate writeGate)
{
    private static readonly System.Linq.Expressions.Expression<Func<Actor, ActorResponse>> ToResponse =
        actor => new ActorResponse(actor.Id, actor.FullName, actor.BirthDate, actor.Biography,
            actor.MovieActors.OrderBy(link => link.MovieId).Select(link => link.MovieId).ToList());

    public Task<PagedResult<ActorResponse>> ListAsync(ActorPageRequest filter, CancellationToken cancellationToken)
        => PagedQuery.ReadAsync(context.Actors.AsNoTracking()
            .OrderBy(actor => actor.FullName).ThenBy(actor => actor.Id).Select(ToResponse),
            filter.Page, filter.PageSize, items => items, cancellationToken);

    private static readonly Func<CineVaultDbContext, int, CancellationToken, Task<ActorResponse?>> ReadActor =
        EF.CompileAsyncQuery((CineVaultDbContext context, int id, CancellationToken cancellationToken) =>
            context.Actors.AsNoTracking().Where(actor => actor.Id == id)
                .Select(ToResponse).FirstOrDefault());

    public Task<ActorResponse?> GetAsync(int id, CancellationToken cancellationToken)
        => ReadActor(context, id, cancellationToken);

    public Task<List<ActorCreatedResponse>?> CreateManyAsync(IReadOnlyList<ActorRequest> requests,
        CancellationToken cancellationToken)
        => writeGate.RunAsync<List<ActorCreatedResponse>?>(async () =>
        {
            var movieIds = requests.SelectMany(request => request.MovieIds ?? []).Distinct().ToArray();
            if (!await MoviesExistAsync(movieIds, cancellationToken))
                return null;

            var actors = requests.Select(request =>
            {
                var item = mapper.Map<Actor>(request);
                foreach (var movieId in (request.MovieIds ?? []).Distinct())
                    item.MovieActors.Add(new MovieActor { MovieId = movieId });
                return item;
            }).ToList();

            context.Actors.AddRange(actors);
            await context.SaveChangesAsync(cancellationToken);
            return actors.Select(item => new ActorCreatedResponse(item.Id, item.FullName)).ToList();
        }, cancellationToken);

    public Task<(bool Found, bool MoviesExist)> UpdateAsync(int id, ActorRequest request,
        CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var item = await context.Actors
                .FirstOrDefaultAsync(actor => actor.Id == id, cancellationToken);
            if (item is null)
                return (false, true);

            if (request.MovieIds is not null)
            {
                var ids = request.MovieIds.Distinct().ToArray();
                if (!await MoviesExistAsync(ids, cancellationToken))
                    return (true, false);

                var existing = await context.MovieActors.IgnoreQueryFilters()
                    .Where(link => link.ActorId == id).ToDictionaryAsync(link => link.MovieId, cancellationToken);
                foreach (var link in existing.Values)
                    link.IsDeleted = !ids.Contains(link.MovieId);
                foreach (var movieId in ids.Where(movieId => !existing.ContainsKey(movieId)))
                    item.MovieActors.Add(new MovieActor { MovieId = movieId });
            }

            mapper.Map(request, item);
            await context.SaveChangesAsync(cancellationToken);
            return (true, true);
        }, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var item = await context.Actors
                .FirstOrDefaultAsync(actor => actor.Id == id, cancellationToken);
            if (item is null)
                return false;

            context.Actors.Remove(item);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }, cancellationToken);

    private async Task<bool> MoviesExistAsync(int[] ids, CancellationToken cancellationToken)
        => ids.Length == 0 || await context.Movies.CountAsync(movie => ids.Contains(movie.Id), cancellationToken) == ids.Length;
}
