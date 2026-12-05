using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.Persistence;

internal sealed partial class CineVaultStore
{
    private static readonly System.Linq.Expressions.Expression<Func<Actor, ActorResponse>> ToResponse =
        actor => new ActorResponse(actor.Id, actor.FullName, actor.BirthDate, actor.Biography,
            actor.MovieActors.OrderBy(link => link.MovieId).Select(link => link.MovieId).ToList());

    public Task<PagedResult<ActorResponse>> ListActorsAsync(ActorPageRequest filter, CancellationToken cancellationToken)
        => PagedQuery.ReadAsync(context.Actors.AsNoTracking()
            .OrderBy(actor => actor.FullName).ThenBy(actor => actor.Id).Select(ToResponse),
            filter.Page, filter.PageSize, items => items, cancellationToken);

    private static readonly Func<CineVaultDbContext, int, CancellationToken, Task<ActorResponse?>> ReadActor =
        EF.CompileAsyncQuery((CineVaultDbContext context, int id, CancellationToken cancellationToken) =>
            context.Actors.AsNoTracking().Where(actor => actor.Id == id)
                .Select(ToResponse).FirstOrDefault());

    public Task<ActorResponse?> GetActorAsync(int id, CancellationToken cancellationToken)
        => ReadActor(context, id, cancellationToken);

    public Task<Actor?> FindActorAsync(int id, CancellationToken cancellationToken)
        => context.Actors.FirstOrDefaultAsync(actor => actor.Id == id, cancellationToken);

    public Task<Dictionary<int, MovieActor>> ReadMovieLinksAsync(int actorId, CancellationToken cancellationToken)
        => context.MovieActors.IgnoreQueryFilters().Where(link => link.ActorId == actorId)
            .ToDictionaryAsync(link => link.MovieId, cancellationToken);

    public void AddActors(List<Actor> actors) => context.Actors.AddRange(actors);

    public void RemoveActor(Actor actor) => context.Actors.Remove(actor);

    public async Task<bool> MoviesExistAsync(int[] ids, CancellationToken cancellationToken)
        => ids.Length == 0 || await context.Movies.CountAsync(movie => ids.Contains(movie.Id), cancellationToken) == ids.Length;
}
