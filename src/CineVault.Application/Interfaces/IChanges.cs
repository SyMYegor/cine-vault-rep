using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Контракт залежності прикладного сервісу. Єгор Садковий.
public interface IChanges
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
