using CineVault.API.Common.Responses;
using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Entities;
using CineVault.Domain.Entities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

public sealed class UserService(CineVaultDbContext context, IMapper mapper, ILogger<UserService> logger)
{
    // ЛР13, завдання 9. Статистика відгуків користувача та його остання активність. Єгор Садковий.
    public async Task<UserStatsResponse?> GetUserStatsAsync(int id, CancellationToken cancellationToken)
    {
        // ЛР13, завдання 13. LEFT JOIN повертає статистику разом із перевіркою існування. Єгор Садковий.
        var aggregates = context.Reviews.AsNoTracking().Where(review => review.UserId == id)
            .GroupBy(review => new { review.UserId, Genre = review.Movie!.Genre ?? "Unspecified" })
            .Select(group => new { group.Key.UserId, group.Key.Genre, Count = (int?)group.Count(),
                Total = group.Sum(review => (long?)review.Rating), Last = group.Max(review => (DateTime?)review.CreatedAt) });
        var rows = await (from user in context.Users.AsNoTracking()
                          where user.Id == id
                          join aggregate in aggregates on user.Id equals aggregate.UserId into groups
                          from groupStats in groups.DefaultIfEmpty()
                          select new { groupStats.Genre, groupStats.Count, groupStats.Total, groupStats.Last })
            .ToListAsync(cancellationToken);
        if (rows.Count == 0)
            return null;

        var count = rows.Sum(row => row.Count ?? 0);
        return new UserStatsResponse(id, count, count == 0 ? 0 : (double)rows.Sum(row => row.Total ?? 0) / count,
            rows.Where(row => row.Count > 0).OrderByDescending(row => row.Count).ThenBy(row => row.Genre)
                .Select(row => new UserGenreStats(row.Genre!, row.Count.GetValueOrDefault())).ToList(),
            rows.Max(row => row.Last));
    }

    // ЛР12, завдання 2. Пошук, сортування та пагінація користувачів через EF Core. Єгор Садковий.
    public async Task<PagedResult<UserSearchResponse>> SearchAsync(UserSearchRequest filter,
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
        var result = await PagedResult<UserSearchResponse>.ReadAsync(sorted.ThenBy(user => user.Id),
            filter.Page, filter.PageSize, mapper.Map<List<UserSearchResponse>>, cancellationToken);
        logger.LogInformation("User search: username filter {HasUsername}, email filter {HasEmail}, " +
            "created after {CreatedAfter}, sort {SortBy}, page {Page}, size {PageSize}, total {Total}",
            !string.IsNullOrWhiteSpace(filter.Username), !string.IsNullOrWhiteSpace(filter.Email),
            filter.CreatedAfter, filter.SortBy, result.Page, result.PageSize, result.Total);
        return result;
    }
}
