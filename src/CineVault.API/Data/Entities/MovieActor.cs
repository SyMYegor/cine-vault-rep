namespace CineVault.API.Data.Entities;

// ЛР13, завдання 5. Зв'язок багато до багатьох між фільмами й акторами. Єгор Садковий.
public sealed class MovieActor : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int MovieId { get; set; }
    public int ActorId { get; set; }
    public Movie Movie { get; set; } = null!;
    public Actor Actor { get; set; } = null!;
}
