using CineVault.Domain.Entities;

namespace CineVault.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<IReadOnlyList<User>> GetAll();
    Task<User?> GetById(int id);
}