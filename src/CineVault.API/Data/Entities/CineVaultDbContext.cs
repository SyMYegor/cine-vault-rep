using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Data.Entities;

public sealed class CineVaultDbContext : DbContext
{
    public required DbSet<Movie> Movies { get; set; }
    public required DbSet<Review> Reviews { get; set; }
    public required DbSet<User> Users { get; set; }

    // ЛР12, завдання 4. Колекція коментарів до відгуків. Єгор Садковий.
    public required DbSet<Comment> Comments { get; set; }

    // ЛР12, завдання 5. Колекція лайків. Єгор Садковий.
    public required DbSet<CommentLike> CommentLikes { get; set; }

    public CineVaultDbContext(DbContextOptions<CineVaultDbContext> options)
        : base(options)
    {
    }

    // ЛР12, завдання 5. Унікальна пара користувача й коментаря в моделі EF Core. Єгор Садковий.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // ЛР12, завдання 6. Унікальна пара користувача й фільму в моделі EF Core. Єгор Садковий.
        modelBuilder.Entity<Review>().HasIndex(review => new { review.UserId, review.MovieId }).IsUnique();
        modelBuilder.Entity<CommentLike>().HasIndex(like => new { like.UserId, like.CommentId }).IsUnique();
    }
}