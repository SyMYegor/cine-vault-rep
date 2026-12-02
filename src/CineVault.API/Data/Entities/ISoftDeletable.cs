namespace CineVault.API.Data.Entities;

// ЛР13, завдання 10. Спільна ознака м'якого видалення. Єгор Садковий.
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}
