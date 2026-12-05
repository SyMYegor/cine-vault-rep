using Mapster;
using System.Security.Cryptography;
using System.Text;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace CineVault.Application.Services;

// ЛР17, завдання 3. Прикладні операції через контракти доступу до даних. Єгор Садковий.
public sealed class UserService(IUserRepository repository, IUserData data, ILogger<UserService> logger,
    ICineVaultWriteGate writeGate) : IUserService
{
    // ЛР13, завдання 9. Статистика відгуків користувача та його остання активність. Єгор Садковий.
    public async Task<UserStatsResponse?> GetUserStatsAsync(int id, CancellationToken cancellationToken)
    {
        var rows = await data.ReadReviewAggregatesAsync(id, cancellationToken);
        if (rows.Count == 0)
            return null;

        var count = rows.Sum(row => row.Count ?? 0);
        return new UserStatsResponse(id, count, count == 0 ? 0 : (double)rows.Sum(row => row.Total ?? 0) / count,
            rows.Where(row => row.Count > 0).OrderByDescending(row => row.Count).ThenBy(row => row.Genre)
                .Select(row => new UserGenreStats(row.Genre!, row.Count.GetValueOrDefault())).ToList(),
            rows.Max(row => row.Last));
    }

    // ЛР12, завдання 2. Журнал пошуку користувачів. Єгор Садковий.
    public async Task<PagedResult<UserSearchResponse>> SearchAsync(UserSearchRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await data.SearchUsersAsync(filter, cancellationToken);
        logger.LogInformation("User search: username filter {HasUsername}, email filter {HasEmail}, " +
            "created after {CreatedAfter}, sort {SortBy}, page {Page}, size {PageSize}, total {Total}",
            !string.IsNullOrWhiteSpace(filter.Username), !string.IsNullOrWhiteSpace(filter.Email),
            filter.CreatedAfter, filter.SortBy, result.Page, result.PageSize, result.Total);
        return result;
    }

    public async Task<UserResponse[]> GetAllAsync() => (await repository.GetAll()).Adapt<UserResponse[]>();

    public async Task<UserResponse?> GetByIdAsync(int id) => (await repository.GetById(id))?.Adapt<UserResponse>();

    public async Task<int> CreateAsync(UserRequest request)
    {
        var user = request.Adapt<User>();
        await repository.Create(user);
        return user.Id;
    }

    public async Task<UserResponse?> UpdateAsync(int id, UserRequest request)
    {
        var user = await repository.GetById(id);
        if (user is null)
            return null;

        request.Adapt(user);
        await repository.Update(user);
        return user.Adapt<UserResponse>();
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var user = await repository.GetById(id);
            if (user is null)
                return false;

            await repository.Delete(user);
            return true;
        }, cancellationToken);

    public async Task<int?> AuthenticateAsync(string username, byte[] password, CancellationToken cancellationToken)
    {
        var candidates = await data.ReadCredentialsAsync(username, cancellationToken);
        var matches = candidates.Where(user =>
            CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(user.Password), password)).Take(2).ToList();
        return matches.Count == 1 ? matches[0].Id : null;
    }
}
