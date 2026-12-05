using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.Persistence;

// ЛР17, завдання 4. Один scoped-контекст для прикладних операцій. Єгор Садковий.
internal sealed partial class CineVaultStore(CineVaultDbContext context, IMapper mapper)
    : IMovieData, IUserData, IReviewData, IActorData, ICommentData
{
    public Task SaveChangesAsync(CancellationToken cancellationToken)
        => context.SaveChangesAsync(cancellationToken);
}
