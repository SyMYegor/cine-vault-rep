using CineVault.API.Data.Entities;
using CineVault.API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using CineVault.API.Services;

namespace CineVault.API.Data.Repositories;

public sealed class ReviewRepository(CineVaultDbContext cineVaultDbContext, MovieSearchCache searchCache)
    : IReviewRepository
{

    public async Task<IReadOnlyList<Review>> GetAllWithDetails()
    {
        return await cineVaultDbContext.Reviews.AsNoTracking()
            .Include(r => r.Movie)
            .Include(r => r.User)
            .ToListAsync();
    }

    public async Task<Review?> GetByIdWithDetails(int id)
    {
        return await cineVaultDbContext.Reviews
            .Include(r => r.Movie)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task Create(Review review)
    {
        await cineVaultDbContext.Reviews.AddAsync(review);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
    }

    public async Task Update(Review review)
    {
        cineVaultDbContext.Reviews.Update(review);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
    }

    public async Task Delete(Review review)
    {
        cineVaultDbContext.Reviews.Remove(review);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
    }
}
