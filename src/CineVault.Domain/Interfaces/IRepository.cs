namespace CineVault.Domain.Interfaces;

// ЛР17, завдання 2. Спільний контракт операцій запису. Єгор Садковий.
public interface IRepository<T> where T : class
{
    Task Create(T entity);
    Task Update(T entity);
    Task Delete(T entity);
}
