using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using CineVault.Application.DTOs.Responses;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Distributed;

using CineVault.Application.Interfaces;

namespace CineVault.Infrastructure.Caching;

// ЛР14, завдання 2. JSON-кеш відгуків окремого фільму на одну хвилину. Єгор Садковий.
public sealed class MovieReviewsCache(IDistributedCache cache, ILogger<MovieReviewsCache> logger) : IMovieReviewsCache, IDisposable
{
    private readonly SemaphoreSlim gate = new(1);
    private static readonly JsonSerializerOptions jsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<ReviewResponse[]?> GetOrLoadAsync(int movieId,
        Func<int, CancellationToken, Task<ReviewResponse[]?>> load, string? requestId,
        CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var key = GetKey(movieId);
            try
            {
                var json = await cache.GetStringAsync(key, cancellationToken);
                if (json is not null && JsonSerializer.Deserialize<ReviewResponse[]>(json, jsonOptions) is { } hit)
                {
                    logger.LogInformation("Reviews from distributed cache, movie {MovieId}, request {RequestId}",
                        movieId, requestId);
                    return hit;
                }
            }
            catch (Exception error) when (error is SqlException or JsonException)
            {
                logger.LogWarning(error, "Could not read review cache for movie {MovieId}", movieId);
            }

            var reviews = await load(movieId, cancellationToken);
            logger.LogInformation("Reviews from DB, movie {MovieId}, request {RequestId}", movieId, requestId);
            if (reviews is null)
                return null;

            try
            {
                await cache.SetStringAsync(key, JsonSerializer.Serialize(reviews, jsonOptions),
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
                    }, cancellationToken);
            }
            catch (SqlException error)
            {
                logger.LogWarning(error, "Could not store review cache for movie {MovieId}", movieId);
            }
            return reviews;
        }
        finally
        {
            gate.Release();
        }
    }

    // ЛР14, завдання 2. Видалення ключа після успішного збереження змін. Єгор Садковий.
    public async Task InvalidateAsync(params int[] movieIds)
    {
        if (movieIds.Length == 0)
            return;

        await gate.WaitAsync();
        try
        {
            foreach (var movieId in movieIds.Distinct())
            {
                try
                {
                    await cache.RemoveAsync(GetKey(movieId));
                    logger.LogInformation("Reviews cache invalidated, movie {MovieId}", movieId);
                }
                catch (SqlException error)
                {
                    logger.LogWarning(error, "Could not invalidate review cache for movie {MovieId}", movieId);
                }
            }
        }
        finally
        {
            gate.Release();
        }
    }

    private static string GetKey(int movieId) => $"reviews_{movieId}";

    public void Dispose() => gate.Dispose();
}
