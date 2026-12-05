using CineVault.Domain.Entities;

namespace CineVault.Domain.Interfaces;

public interface IReviewRepository : IRepository<Review>
{
    Task<IReadOnlyList<Review>> GetAllWithDetails();
    Task<Review?> GetByIdWithDetails(int id);
}
