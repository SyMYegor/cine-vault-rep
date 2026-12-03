using CineVault.API.Data.Entities;
using CineVault.API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using CineVault.API.Services;

namespace CineVault.API.Data.Repositories;

public sealed class UserRepository(CineVaultDbContext cineVaultDbContext, MovieSearchCache searchCache)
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
        cineVaultDbContext.Users.Update(user);
        await cineVaultDbContext.SaveChangesAsync();
    }

    public async Task Delete(User user)
    {
        cineVaultDbContext.Users.Remove(user);
        await cineVaultDbContext.SaveChangesAsync();
        searchCache.Invalidate();
    }
}