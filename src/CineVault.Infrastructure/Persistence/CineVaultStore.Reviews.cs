using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.Persistence;

internal sealed partial class CineVaultStore
{
    public async Task<ReviewResponse[]?> LoadByMovieAsync(int movieId, CancellationToken cancellationToken)
    {
        var reviews = await context.Reviews.AsNoTracking().Where(review => review.MovieId == movieId)
            .OrderByDescending(review => review.CreatedAt).ThenByDescending(review => review.Id)
            .ProjectToType<ReviewResponse>(mapper.Config)
            .ToArrayAsync(cancellationToken);
        if (reviews.Length == 0 && !await context.Movies.AnyAsync(movie => movie.Id == movieId, cancellationToken))
            return null;

        return reviews;
    }

    public Task<Review?> FindReviewAsync(int id, CancellationToken cancellationToken)
        => context.Reviews.FirstOrDefaultAsync(review => review.Id == id, cancellationToken);

    public Task<Movie?> FindMovieAsync(int id, CancellationToken cancellationToken)
        => context.Movies.FirstOrDefaultAsync(movie => movie.Id == id, cancellationToken);

    public Task<User?> FindUserAsync(int id, CancellationToken cancellationToken)
        => context.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<Review?> FindReviewForUserAsync(int movieId, int userId, CancellationToken cancellationToken)
        => context.Reviews.Where(review => review.MovieId == movieId && review.UserId == userId)
            .OrderBy(review => review.Id).FirstOrDefaultAsync(cancellationToken);

    public void AddReview(Review review) => context.Reviews.Add(review);
}
