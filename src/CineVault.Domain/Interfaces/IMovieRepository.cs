using CineVault.Domain.Entities;

namespace CineVault.Domain.Interfaces;

public interface IMovieRepository : IRepository<Movie>
{
    Task<IReadOnlyList<Movie>> GetAll();
    Task<Movie?> GetById(int id);
}
