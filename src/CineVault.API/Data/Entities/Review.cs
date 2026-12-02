namespace CineVault.API.Data.Entities;

public sealed class Review : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public required int MovieId { get; set; }
    public required int UserId { get; set; }
    public required int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Movie? Movie { get; set; }
    public User? User { get; set; }
    // ЛР12, завдання 4. Зв’язок із коментарями. Єгор Садковий.
    public ICollection<Comment> Comments { get; set; } = [];
}