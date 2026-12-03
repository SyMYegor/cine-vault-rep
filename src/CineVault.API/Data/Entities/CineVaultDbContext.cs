using Microsoft.EntityFrameworkCore;
using CineVault.API.Data.Configurations;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CineVault.API.Data.Entities;

public sealed class CineVaultDbContext : DbContext
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<MovieStatistic> MovieStatistics => Set<MovieStatistic>();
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
        ChangeTracker.CascadeDeleteTiming = CascadeTiming.Never;
        ChangeTracker.DeleteOrphansTiming = CascadeTiming.Never;
    }

    // ЛР13, завдання 10. Перетворення DELETE на зміну IsDeleted. Єгор Садковий.
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        MarkDeleted();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        MarkDeleted();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void MarkDeleted()
    {
        foreach (var entry in ChangeTracker.Entries<ISoftDeletable>()
                     .Where(entry => entry.State == EntityState.Deleted).ToList())
        {
            entry.State = EntityState.Unchanged;
            var deleted = entry.Property(item => item.IsDeleted);
            deleted.CurrentValue = true;
            deleted.IsModified = true;
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CineVaultFieldLengths.Configure(modelBuilder);
        // ЛР15, завдання 1. Один рядок статистики на фільм. Єгор Садковий.
        modelBuilder.Entity<MovieStatistic>(statistic =>
        {
            statistic.HasIndex(item => item.MovieId).IsUnique();
            statistic.HasOne<Movie>().WithOne().HasForeignKey<MovieStatistic>(item => item.MovieId)
                .OnDelete(DeleteBehavior.NoAction);
            statistic.Property(item => item.LastUpdated)
                .HasConversion(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
        });
        modelBuilder.Entity<Movie>().HasQueryFilter(movie => !movie.IsDeleted);
        modelBuilder.Entity<User>().HasQueryFilter(user => !user.IsDeleted);
        modelBuilder.Entity<Actor>().HasQueryFilter(actor => !actor.IsDeleted);
        modelBuilder.Entity<Review>().HasQueryFilter(review => !review.IsDeleted
            && !review.Movie!.IsDeleted && !review.User!.IsDeleted);
        modelBuilder.Entity<Comment>().HasQueryFilter(comment => !comment.IsDeleted
            && !comment.User.IsDeleted && !comment.Review.IsDeleted);
        modelBuilder.Entity<CommentLike>().HasQueryFilter(like => !like.IsDeleted
            && !like.User.IsDeleted && !like.Comment.IsDeleted);
        modelBuilder.Entity<MovieActor>().HasQueryFilter(link => !link.IsDeleted
            && !link.Actor.IsDeleted && !link.Movie.IsDeleted);
        // ЛР13, завдання 7. Унікальна пошта та назва фільму в межах дати випуску. Єгор Садковий.
        modelBuilder.Entity<User>().Property(user => user.Email).HasMaxLength(254);
        modelBuilder.Entity<User>().HasIndex(user => user.Email).IsUnique().HasFilter("[IsDeleted] = 0");
        modelBuilder.Entity<Movie>().Property(movie => movie.Title).HasMaxLength(200);
        modelBuilder.Entity<Movie>().HasIndex(movie => new { movie.Title, movie.ReleaseDate }).IsUnique().HasFilter("[IsDeleted] = 0");
        modelBuilder.Entity<MovieActor>().HasKey(link => new { link.MovieId, link.ActorId });

        // ЛР13, завдання 6. Явні зовнішні ключі моделі CineVault. Єгор Садковий.
        modelBuilder.Entity<Review>().HasOne(review => review.Movie).WithMany(movie => movie.Reviews)
            .HasForeignKey(review => review.MovieId).OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<Review>().HasOne(review => review.User).WithMany(user => user.Reviews)
            .HasForeignKey(review => review.UserId).OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<Comment>().HasOne(comment => comment.User).WithMany(user => user.Comments)
            .HasForeignKey(comment => comment.UserId).OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<Comment>().HasOne(comment => comment.Review).WithMany(review => review.Comments)
            .HasForeignKey(comment => comment.ReviewId).OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<CommentLike>().HasOne(like => like.User).WithMany(user => user.CommentLikes)
            .HasForeignKey(like => like.UserId).OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<CommentLike>().HasOne(like => like.Comment).WithMany(comment => comment.Likes)
            .HasForeignKey(like => like.CommentId).OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<MovieActor>().HasOne(link => link.Movie).WithMany(movie => movie.MovieActors)
            .HasForeignKey(link => link.MovieId).OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<MovieActor>().HasOne(link => link.Actor).WithMany(actor => actor.MovieActors)
            .HasForeignKey(link => link.ActorId).OnDelete(DeleteBehavior.NoAction);
        // ЛР12, завдання 6. Унікальна пара користувача й фільму в моделі EF Core. Єгор Садковий.
        modelBuilder.Entity<Review>().HasIndex(review => new { review.UserId, review.MovieId }).IsUnique().HasFilter("[IsDeleted] = 0");
        // ЛР13, завдання 4. Індекс останніх відгуків конкретного фільму. Єгор Садковий.
        modelBuilder.Entity<Review>().HasIndex(review => new { review.MovieId, review.CreatedAt });
        modelBuilder.Entity<CommentLike>().HasIndex(like => new { like.UserId, like.CommentId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}