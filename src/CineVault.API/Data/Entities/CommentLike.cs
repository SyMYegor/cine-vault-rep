namespace CineVault.API.Data.Entities;

// ЛР12, завдання 5. Лайк зареєстрованого користувача до коментаря. Єгор Садковий.
public sealed class CommentLike : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int CommentId { get; set; }
    public Comment Comment { get; set; } = null!;
}
