using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using Microsoft.Extensions.Caching.Memory;

using CineVault.Application.Interfaces;

namespace CineVault.Infrastructure.Caching;

// ЛР14, завдання 1. Кеш пошуку фільмів з абсолютним терміном дії. Єгор Садковий.
public sealed class MovieSearchCache(IMemoryCache cache, ILogger<MovieSearchCache> logger) : IMovieSearchCache
{
    private const string Prefix = "movies_search_cache";
    private long generation;

    public async Task<PagedResult<MovieResponse>> GetOrLoadAsync(MovieSearchRequest filter,
        Func<MovieSearchRequest, CancellationToken, Task<PagedResult<MovieResponse>>> search,
        string? requestId, CancellationToken cancellationToken)
    {
        var key = $"{Prefix}:{Interlocked.Read(ref generation)}:{JsonSerializer.Serialize(filter)}";
        if (cache.TryGetValue<PagedResult<MovieResponse>>(key, out var hit) && hit is not null)
        {
            logger.LogInformation("Data from cache, request {RequestId}", requestId);
            return hit;
        }

        var result = await search(filter, cancellationToken);
        cache.Set(key, result, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3)
        });
        logger.LogInformation("Data from DB, request {RequestId}", requestId);
        return result;
    }

    // ЛР14, завдання 1. Зміна покоління робить попередні результати недоступними. Єгор Садковий.
    public void Invalidate() => Interlocked.Increment(ref generation);
}
