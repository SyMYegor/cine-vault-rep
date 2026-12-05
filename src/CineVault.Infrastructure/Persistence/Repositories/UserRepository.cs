using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using CineVault.Application.Interfaces;

namespace CineVault.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(CineVaultDbContext cineVaultDbContext, IMovieSearchCache searchCache, IMovieReviewsCache reviewsCache)
    : IUserRepository
{

    public async Task<IReadOnlyList<User>> GetAll()
    {
        return await cineVaultDbContext.Users.AsNoTracking().ToListAsync();
    }

    public async Task<User?> GetById(int id)
    {
        return await cineVaultDbContext.Users.FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task Create(User user)
    {
        await cineVaultDbContext.Users.AddAsync(user);
        await cineVaultDbContext.SaveChangesAsync();
    }

    public async Task Update(User user)
    {
        var movieIds = await FindReviewedMoviesAsync(user.Id);
        cineVaultDbContext.Users.Update(user);
        await cineVaultDbContext.SaveChangesAsync();
        await reviewsCache.InvalidateAsync(movieIds);
    }

    public async Task Delete(User user)
    {
        var movieIds = await FindReviewedMoviesAsync(user.Id);
        cineVaultDbContext.Users.Remove(user);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
        await reviewsCache.InvalidateAsync(movieIds);
    }

    private Task<int[]> FindReviewedMoviesAsync(int userId)
        => cineVaultDbContext.Reviews.Where(review => review.UserId == userId)
            .Select(review => review.MovieId).Distinct().ToArrayAsync();
}