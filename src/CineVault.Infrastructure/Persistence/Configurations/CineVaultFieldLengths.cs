using CineVault.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.Persistence.Configurations;

// ЛР13, завдання 8. Довжини текстових полів у Fluent API. Єгор Садковий.
internal static class CineVaultFieldLengths
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        var movies = modelBuilder.Entity<Movie>();
        movies.Property(movie => movie.OriginalTitle).HasMaxLength(200);
        movies.Property(movie => movie.Description).HasMaxLength(2000);
        movies.Property(movie => movie.Genre).HasMaxLength(100);
        movies.Property(movie => movie.Director).HasMaxLength(160);

        var users = modelBuilder.Entity<User>();
        users.Property(user => user.Username).HasMaxLength(100);
        users.Property(user => user.Password).HasMaxLength(256);

        var actors = modelBuilder.Entity<Actor>();
        actors.Property(actor => actor.FullName).HasMaxLength(160);
        actors.Property(actor => actor.Biography).HasMaxLength(2000);

        modelBuilder.Entity<Review>().Property(review => review.Comment).HasMaxLength(1000);
        modelBuilder.Entity<Comment>().Property(comment => comment.Text).HasMaxLength(1000);
    }
}
