using CineVault.API.Common.Responses;
using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Entities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

public sealed class UserService(CineVaultDbContext context, IMapper mapper, ILogger<UserService> logger)
{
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
