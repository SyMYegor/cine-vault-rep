using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System.Data;
using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.BackgroundServices;

// ЛР15, завдання 1. Періодичне оновлення статистики фільмів. Єгор Садковий.
public sealed class MovieStatsUpdaterService(IServiceScopeFactory scopeFactory,
    ILogger<MovieStatsUpdaterService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                // ЛР15, завдання 3. Результат циклу в Serilog. Єгор Садковий.
                var (added, updated) = await UpdateStatsAsync(stoppingToken);
                logger.LogInformation("Movie stats updated: {New} new, {Updated} updated", added, updated);
            }
            catch (Exception error) when (error is SqlException or DbUpdateException)
            {
                logger.LogError(error, "Background task {TaskName} failed", nameof(MovieStatsUpdaterService));
            }
        }
    }

    private async Task<(int New, int Updated)> UpdateStatsAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CineVaultDbContext>();
        await using var transaction =
            await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        // У статистиці зберігаємо також видалені фільми та їхні невидалені відгуки. Єгор Садковий.
        var reviews = context.Reviews.IgnoreQueryFilters()
            .Where(review => !review.IsDeleted && !review.User!.IsDeleted)
            .GroupBy(review => review.MovieId)
            .Select(group => new
            {
                MovieId = group.Key,
                AverageRating = (double?)group.Average(review => (double)review.Rating),
                Count = (int?)group.Count()
            });
        var comments = context.Comments.IgnoreQueryFilters()
            .Where(comment => !comment.IsDeleted && !comment.User.IsDeleted
                && !comment.Review.IsDeleted && !comment.Review.User!.IsDeleted)
            .GroupBy(comment => comment.Review.MovieId)
            .Select(group => new { MovieId = group.Key, Count = (int?)group.Count() });
        var calculated = await (
            from movie in context.Movies.IgnoreQueryFilters().AsNoTracking()
            join review in reviews on movie.Id equals review.MovieId into reviewGroup
            from review in reviewGroup.DefaultIfEmpty()
            join comment in comments on movie.Id equals comment.MovieId into commentGroup
            from comment in commentGroup.DefaultIfEmpty()
            select new
            {
                MovieId = movie.Id,
                movie.IsDeleted,
                AverageRating = review.AverageRating ?? 0,
                ReviewsCount = review.Count ?? 0,
                CommentsCount = comment.Count ?? 0
            }).ToListAsync(cancellationToken);
        var existing = await context.MovieStatistics.ToDictionaryAsync(item => item.MovieId, cancellationToken);

        var newCount = 0;
        var updatedCount = 0;
        var now = DateTime.UtcNow;
        foreach (var item in calculated)
        {
            if (!existing.TryGetValue(item.MovieId, out var statistic))
            {
                statistic = new MovieStatistic { MovieId = item.MovieId };
                context.MovieStatistics.Add(statistic);
                newCount++;
            }
            else
            {
                if (statistic.AverageRating == item.AverageRating && statistic.ReviewsCount == item.ReviewsCount
                    && statistic.CommentsCount == item.CommentsCount && statistic.IsDeleted == item.IsDeleted)
                    continue;

                updatedCount++;
            }

            statistic.AverageRating = item.AverageRating;
            statistic.ReviewsCount = item.ReviewsCount;
            statistic.CommentsCount = item.CommentsCount;
            statistic.IsDeleted = item.IsDeleted;
            statistic.LastUpdated = now;
        }

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return (newCount, updatedCount);
    }
}
