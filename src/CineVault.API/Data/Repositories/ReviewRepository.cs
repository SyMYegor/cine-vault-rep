using CineVault.API.Data.Entities;
using CineVault.API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Data.Repositories;

public sealed class ReviewRepository : IReviewRepository
{
    private readonly CineVaultDbContext cineVaultDbContext;

    public ReviewRepository(CineVaultDbContext cineVaultDbContext)
    {
        this.cineVaultDbContext = cineVaultDbContext;
    }

    public async Task<IReadOnlyList<Review>> GetAllWithDetails()
    {
        return await this.cineVaultDbContext.Reviews
            .Include(r => r.Movie)
            .Include(r => r.User)
            .ToListAsync();
    }

    public async Task<Review?> GetByIdWithDetails(int id)
    {
        return await this.cineVaultDbContext.Reviews
            .Include(r => r.Movie)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task Create(Review review)
    {
        await this.cineVaultDbContext.Reviews.AddAsync(review);
        await this.cineVaultDbContext.SaveChangesAsync();
    }

    public async Task Update(Review review)
    {
        this.cineVaultDbContext.Reviews.Update(review);
        await this.cineVaultDbContext.SaveChangesAsync();
    }

    public async Task Delete(Review review)
    {
        // ЛР12, завдання 4. Підвантаження коментарів для каскадного видалення в InMemory. Єгор Садковий.
        await this.cineVaultDbContext.Entry(review).Collection(item => item.Comments).Query()
            .Include(comment => comment.Likes).LoadAsync();
        this.cineVaultDbContext.Reviews.Remove(review);
        await this.cineVaultDbContext.SaveChangesAsync();
    }
}
