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
    public Task<List<UserReviewAggregate>> ReadReviewAggregatesAsync(int id, CancellationToken cancellationToken)
    {
        // ЛР13, завдання 13. LEFT JOIN повертає статистику разом із перевіркою існування. Єгор Садковий.
        var aggregates = context.Reviews.AsNoTracking().Where(review => review.UserId == id)
            .GroupBy(review => new { review.UserId, Genre = review.Movie!.Genre ?? "Unspecified" })
            .Select(group => new { group.Key.UserId, group.Key.Genre, Count = (int?)group.Count(),
                Total = group.Sum(review => (long?)review.Rating), Last = group.Max(review => (DateTime?)review.CreatedAt) });
        return (from user in context.Users.AsNoTracking()
                          where user.Id == id
                          join aggregate in aggregates on user.Id equals aggregate.UserId into groups
                          from groupStats in groups.DefaultIfEmpty()
                          select new UserReviewAggregate(groupStats.Genre, groupStats.Count, groupStats.Total, groupStats.Last))
            .ToListAsync(cancellationToken);
    }

    // ЛР12, завдання 2. Пошук, сортування та пагінація користувачів через EF Core. Єгор Садковий.
    public Task<PagedResult<UserSearchResponse>> SearchUsersAsync(UserSearchRequest filter,
        CancellationToken cancellationToken)
    {
        var query = context.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Username))
            query = query.Where(user => user.Username.Contains(filter.Username));
        if (!string.IsNullOrWhiteSpace(filter.Email))
            query = query.Where(user => user.Email.Contains(filter.Email));
        if (filter.CreatedAfter is { } after)
            query = query.Where(user => user.CreatedAt > after.UtcDateTime);

        var sorted = filter.SortBy == "email" ? query.OrderBy(user => user.Email) : query.OrderBy(user => user.Username);
        return PagedQuery.ReadAsync(sorted.ThenBy(user => user.Id),
            filter.Page, filter.PageSize, mapper.Map<List<UserSearchResponse>>, cancellationToken);
    }

    public Task<List<UserCredentials>> ReadCredentialsAsync(string username, CancellationToken cancellationToken)
        => context.Users.AsNoTracking().Where(user => user.Username == username)
            .Select(user => new UserCredentials(user.Id, user.Password)).ToListAsync(cancellationToken);
}
