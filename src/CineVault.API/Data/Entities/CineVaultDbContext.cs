using Microsoft.EntityFrameworkCore;
using CineVault.API.Data.Configurations;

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
        CineVaultFieldLengths.Configure(modelBuilder);
        // ЛР13, завдання 7. Унікальна пошта та назва фільму в межах дати випуску. Єгор Садковий.
        modelBuilder.Entity<User>().Property(user => user.Email).HasMaxLength(254);
        modelBuilder.Entity<User>().HasIndex(user => user.Email).IsUnique();
        modelBuilder.Entity<Movie>().Property(movie => movie.Title).HasMaxLength(200);
        modelBuilder.Entity<Movie>().HasIndex(movie => new { movie.Title, movie.ReleaseDate }).IsUnique().HasFilter(null);
        modelBuilder.Entity<MovieActor>().HasKey(link => new { link.MovieId, link.ActorId });

        // ЛР13, завдання 6. Явні зовнішні ключі моделі CineVault. Єгор Садковий.
        modelBuilder.Entity<Review>().HasOne(review => review.Movie).WithMany(movie => movie.Reviews)
            .HasForeignKey(review => review.MovieId).OnDelete(DeleteBehavior.ClientCascade);
        modelBuilder.Entity<Review>().HasOne(review => review.User).WithMany(user => user.Reviews)
            .HasForeignKey(review => review.UserId).OnDelete(DeleteBehavior.ClientCascade);
        modelBuilder.Entity<Comment>().HasOne(comment => comment.User).WithMany(user => user.Comments)
            .HasForeignKey(comment => comment.UserId).OnDelete(DeleteBehavior.ClientCascade);
        modelBuilder.Entity<Comment>().HasOne(comment => comment.Review).WithMany(review => review.Comments)
            .HasForeignKey(comment => comment.ReviewId).OnDelete(DeleteBehavior.ClientCascade);
        modelBuilder.Entity<CommentLike>().HasOne(like => like.User).WithMany(user => user.CommentLikes)
            .HasForeignKey(like => like.UserId).OnDelete(DeleteBehavior.ClientCascade);
        modelBuilder.Entity<CommentLike>().HasOne(like => like.Comment).WithMany(comment => comment.Likes)
            .HasForeignKey(like => like.CommentId).OnDelete(DeleteBehavior.ClientCascade);
        modelBuilder.Entity<MovieActor>().HasOne(link => link.Movie).WithMany(movie => movie.MovieActors)
            .HasForeignKey(link => link.MovieId).OnDelete(DeleteBehavior.ClientCascade);
        modelBuilder.Entity<MovieActor>().HasOne(link => link.Actor).WithMany(actor => actor.MovieActors)
            .HasForeignKey(link => link.ActorId).OnDelete(DeleteBehavior.ClientCascade);
        // ЛР12, завдання 6. Унікальна пара користувача й фільму в моделі EF Core. Єгор Садковий.
        modelBuilder.Entity<Review>().HasIndex(review => new { review.UserId, review.MovieId }).IsUnique();
        // ЛР13, завдання 4. Індекс останніх відгуків конкретного фільму. Єгор Садковий.
        modelBuilder.Entity<Review>().HasIndex(review => new { review.MovieId, review.CreatedAt });
        modelBuilder.Entity<CommentLike>().HasIndex(like => new { like.UserId, like.CommentId }).IsUnique();
    }
}