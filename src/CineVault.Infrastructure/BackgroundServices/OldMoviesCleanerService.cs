using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System.Data;
using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using CineVault.Application.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.BackgroundServices;

// ЛР15, завдання 2. М'яке видалення застарілих фільмів. Єгор Садковий.
public sealed class OldMoviesCleanerService(IServiceScopeFactory scopeFactory, ICineVaultWriteGate writeGate,
    IMovieSearchCache searchCache, IMovieReviewsCache reviewsCache,
    ILogger<OldMoviesCleanerService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(45));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                // ЛР15, завдання 3. Результат циклу в Serilog. Єгор Садковий.
                var deleted = await writeGate.RunAsync(() => CleanOldMoviesAsync(stoppingToken), stoppingToken);
                logger.LogInformation("Old movies cleaned: {Deleted} deleted", deleted);
            }
            catch (Exception error) when (error is SqlException or DbUpdateException)
            {
                logger.LogError(error, "Background task {TaskName} failed", nameof(OldMoviesCleanerService));
            }
        }
    }

    private async Task<int> CleanOldMoviesAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CineVaultDbContext>();
        await using var transaction =
            await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var now = DateTime.UtcNow;
        var reviewCutoff = now.AddYears(-2);
        var releaseCutoff = DateOnly.FromDateTime(now).AddYears(-3);
        var candidates = context.Movies.Where(movie =>
            !movie.Reviews.Any(review => review.CreatedAt >= reviewCutoff)
            && (movie.Reviews.Any() || movie.ReleaseDate < releaseCutoff));
        var ids = await candidates.Select(movie => movie.Id).ToArrayAsync(cancellationToken);
        if (ids.Length == 0)
            return 0;

        var deleted = await candidates.ExecuteUpdateAsync(update => update
            .SetProperty(movie => movie.IsDeleted, true)
            .SetProperty(movie => movie.DeletedAt, (DateTime?)now), cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        // Після збереження очищаємо кеші даних, які стали неактуальними. Єгор Садковий.
        searchCache.Invalidate();
        await reviewsCache.InvalidateAsync(ids);
        return deleted;
    }
}
