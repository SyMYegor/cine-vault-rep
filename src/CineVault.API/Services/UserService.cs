using CineVault.API.Common.Responses;
using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Entities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

public sealed class UserService(CineVaultDbContext context, IMapper mapper, ILogger<UserService> logger)
{
    // ЛР13, завдання 9. Статистика відгуків користувача та його остання активність. Єгор Садковий.
    public async Task<UserStatsResponse?> GetUserStatsAsync(int id, CancellationToken cancellationToken)
    {
        if (!await context.Users.AnyAsync(user => user.Id == id, cancellationToken))
            return null;

        var groups = await context.Reviews.AsNoTracking().Where(review => review.UserId == id)
            .GroupBy(review => review.Movie!.Genre ?? "Unspecified")
            .Select(group => new { Genre = group.Key, Count = group.Count(),
                Total = group.Sum(review => (long)review.Rating), Last = group.Max(review => review.CreatedAt) })
            .ToListAsync(cancellationToken);
        var count = groups.Sum(group => group.Count);
        return new UserStatsResponse(id, count, count == 0 ? 0 : (double)groups.Sum(group => group.Total) / count,
            groups.OrderByDescending(group => group.Count).ThenBy(group => group.Genre)
                .Select(group => new UserGenreStats(group.Genre, group.Count)).ToList(),
            groups.Max(group => (DateTime?)group.Last));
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
