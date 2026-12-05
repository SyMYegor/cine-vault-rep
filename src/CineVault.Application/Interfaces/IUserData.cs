using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Контракт залежності прикладного сервісу. Єгор Садковий.
public interface IUserData
{
    Task<List<UserReviewAggregate>> ReadReviewAggregatesAsync(int id, CancellationToken cancellationToken);
    Task<PagedResult<UserSearchResponse>> SearchUsersAsync(UserSearchRequest filter, CancellationToken cancellationToken);
    Task<List<UserCredentials>> ReadCredentialsAsync(string username, CancellationToken cancellationToken);
}

public sealed record UserReviewAggregate(string? Genre, int? Count, long? Total, DateTime? Last);
public sealed record UserCredentials(int Id, string Password);
