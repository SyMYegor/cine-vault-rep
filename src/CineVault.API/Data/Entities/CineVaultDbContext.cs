using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Data.Entities;

public sealed class CineVaultDbContext : DbContext
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<MovieActor> MovieActors => Set<MovieActor>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<User> Users => Set<User>();

    // ЛР12, завдання 4. Колекція коментарів до відгуків. Єгор Садковий.
    public DbSet<Comment> Comments => Set<Comment>();

    // ЛР12, завдання 5. Колекція лайків. Єгор Садковий.
    public DbSet<CommentLike> CommentLikes => Set<CommentLike>();

    public CineVaultDbContext(DbContextOptions<CineVaultDbContext> options)
        : base(options)
    {
    }

    // ЛР12, завдання 5. Унікальна пара користувача й коментаря в моделі EF Core. Єгор Садковий.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<MovieActor>().HasKey(link => new { link.MovieId, link.ActorId });

        // ЛР13, завдання 1. Каскадне видалення відстежених записів без кількох каскадних шляхів у SQL Server. Єгор Садковий.
        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(entity => entity.GetForeignKeys()))
            foreignKey.DeleteBehavior = DeleteBehavior.ClientCascade;
        // ЛР12, завдання 6. Унікальна пара користувача й фільму в моделі EF Core. Єгор Садковий.
        modelBuilder.Entity<Review>().HasIndex(review => new { review.UserId, review.MovieId }).IsUnique();
        // ЛР13, завдання 4. Індекс останніх відгуків конкретного фільму. Єгор Садковий.
        modelBuilder.Entity<Review>().HasIndex(review => new { review.MovieId, review.CreatedAt });
        modelBuilder.Entity<CommentLike>().HasIndex(like => new { like.UserId, like.CommentId }).IsUnique();
    }
}