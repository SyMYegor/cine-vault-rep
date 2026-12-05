using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

using CineVault.Application.Services;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Операції прикладного сервісу для API. Єгор Садковий.
public interface IUserService
{
    Task<UserResponse[]> GetAllAsync();
    Task<UserResponse?> GetByIdAsync(int id);
    Task<UserStatsResponse?> GetUserStatsAsync(int id, CancellationToken cancellationToken);
    Task<PagedResult<UserSearchResponse>> SearchAsync(UserSearchRequest filter, CancellationToken cancellationToken);
    Task<int> CreateAsync(UserRequest request);
    Task<UserResponse?> UpdateAsync(int id, UserRequest request);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<int?> AuthenticateAsync(string username, byte[] password, CancellationToken cancellationToken);
}
