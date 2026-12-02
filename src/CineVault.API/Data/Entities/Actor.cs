namespace CineVault.API.Data.Entities;

// ЛР13, завдання 5. Актор і його зв'язки з фільмами. Єгор Садковий.
public sealed class Actor : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public required string FullName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string? Biography { get; set; }
    public ICollection<MovieActor> MovieActors { get; set; } = [];
}
