namespace CineVault.API.Data.Entities;

// ЛР12, завдання 4. Коментар із рейтингом до відгуку. Єгор Садковий.
public sealed class Comment : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public string? Text { get; set; }
    public int Rating { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int ReviewId { get; set; }
    public Review Review { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // ЛР12, завдання 5. Зв’язок із лайками. Єгор Садковий.
    public ICollection<CommentLike> Likes { get; set; } = [];
}
