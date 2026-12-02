using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Entities;
using MapsterMapper;

namespace CineVault.API.Services;

public sealed class MovieService(CineVaultDbContext context, IMapper mapper, ILogger<MovieService> logger)
{
    // ЛР12, завдання 1. Збереження колекції фільмів через EF Core. Єгор Садковий.
    public async Task<List<MovieCreatedResponse>> BulkCreateAsync(List<CreateMovieRequest> requests,
        CancellationToken cancellationToken)
    {
        var movies = mapper.Map<List<Movie>>(requests);
        await context.Movies.AddRangeAsync(movies, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Bulk created {Count} movies", movies.Count);
        return mapper.Map<List<MovieCreatedResponse>>(movies);
    }
}
