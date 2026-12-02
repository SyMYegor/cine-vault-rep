using CineVault.API.Data.Entities;
using CineVault.API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Data.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly CineVaultDbContext cineVaultDbContext;

    public UserRepository(CineVaultDbContext cineVaultDbContext)
    {
        this.cineVaultDbContext = cineVaultDbContext;
    }

    public async Task<IReadOnlyList<User>> GetAll()
    {
        return await this.cineVaultDbContext.Users.ToListAsync();
    }

    public async Task<User?> GetById(int id)
    {
        return await this.cineVaultDbContext.Users.FindAsync(id);
    }

    public async Task Create(User user)
    {
        await this.cineVaultDbContext.Users.AddAsync(user);
        await this.cineVaultDbContext.SaveChangesAsync();
    }

    public async Task Update(User user)
    {
        this.cineVaultDbContext.Users.Update(user);
        await this.cineVaultDbContext.SaveChangesAsync();
    }

    public async Task Delete(User user)
    {
        // ЛР12, завдання 4. Підвантаження залежних відгуків та коментарів. Єгор Садковий.
        await this.cineVaultDbContext.Entry(user).Collection(item => item.Comments).Query()
            .Include(comment => comment.Likes).LoadAsync();
        await this.cineVaultDbContext.Entry(user).Collection(item => item.CommentLikes).LoadAsync();
        await this.cineVaultDbContext.Entry(user).Collection(item => item.Reviews).Query()
            .Include(review => review.Comments).ThenInclude(comment => comment.Likes).LoadAsync();
        this.cineVaultDbContext.Users.Remove(user);
        await this.cineVaultDbContext.SaveChangesAsync();
    }
}