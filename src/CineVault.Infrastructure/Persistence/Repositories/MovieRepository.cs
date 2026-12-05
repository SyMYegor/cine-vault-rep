using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using CineVault.Infrastructure.Caching;

namespace CineVault.Infrastructure.Persistence.Repositories;

public sealed class MovieRepository(CineVaultDbContext cineVaultDbContext, MovieSearchCache searchCache, MovieReviewsCache reviewsCache)
    : IMovieRepository
{

    public async Task<IReadOnlyList<Movie>> GetAll()
    {
        return await cineVaultDbContext.Movies.AsNoTracking()
            .Include(m => m.Reviews)
            .ToListAsync();
    }

    public async Task<Movie?> GetById(int id)
    {
        return await cineVaultDbContext.Movies
            .Include(m => m.Reviews)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task Create(Movie movie)
    {
        await cineVaultDbContext.Movies.AddAsync(movie);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
    }

    public async Task Update(Movie movie)
    {
        cineVaultDbContext.Movies.Update(movie);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
        await reviewsCache.InvalidateAsync(movie.Id);
    }

    public async Task Delete(Movie movie)
    {
        cineVaultDbContext.Movies.Remove(movie);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
        await reviewsCache.InvalidateAsync(movie.Id);
    }
}