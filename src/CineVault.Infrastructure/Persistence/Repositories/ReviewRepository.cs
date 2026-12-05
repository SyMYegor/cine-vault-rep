using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using CineVault.Application.Interfaces;

namespace CineVault.Infrastructure.Persistence.Repositories;

public sealed class ReviewRepository(CineVaultDbContext cineVaultDbContext, IMovieSearchCache searchCache, IMovieReviewsCache reviewsCache)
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
        await reviewsCache.InvalidateAsync(review.MovieId);
    }

    public async Task Update(Review review)
    {
        var previousMovieId = cineVaultDbContext.Entry(review).Property(item => item.MovieId).OriginalValue;
        cineVaultDbContext.Reviews.Update(review);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
        await reviewsCache.InvalidateAsync(previousMovieId, review.MovieId);
    }

    public async Task Delete(Review review)
    {
        cineVaultDbContext.Reviews.Remove(review);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
        await reviewsCache.InvalidateAsync(review.MovieId);
    }
}
