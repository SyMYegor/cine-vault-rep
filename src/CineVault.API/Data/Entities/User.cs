namespace CineVault.API.Data.Entities;

public sealed class User : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    // ЛР12, завдання 2. Дата реєстрації для пошуку користувачів. Єгор Садковий.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Review> Reviews { get; set; } = [];
    // ЛР12, завдання 4. Зв’язок із коментарями. Єгор Садковий.
    public ICollection<Comment> Comments { get; set; } = [];
    // ЛР12, завдання 5. Зв’язок із лайками. Єгор Садковий.
    public ICollection<CommentLike> CommentLikes { get; set; } = [];
}