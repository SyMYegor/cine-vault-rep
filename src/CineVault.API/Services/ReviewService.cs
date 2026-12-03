using CineVault.API.Controllers.Requests;
using CineVault.API.Data.Entities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

// ЛР12, завдання 6. Створення або оновлення єдиного відгуку користувача на фільм. Єгор Садковий.
public sealed class ReviewService(CineVaultDbContext context, IMapper mapper,
    CineVaultWriteGate writeGate, ILogger<ReviewService> logger, MovieSearchCache searchCache)
{
    public Task<ReviewWriteResult> SaveAsync(int? id, ReviewRequest request, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            Review? current = null;
            if (id is int reviewId)
            {
                current = await context.Reviews.FirstOrDefaultAsync(review => review.Id == reviewId, cancellationToken);
                if (current is null)
                    return new ReviewWriteResult(ReviewWriteStatus.NotFound);
            }

            if (request.Rating is < 1 or > 10)
                return new ReviewWriteResult(ReviewWriteStatus.InvalidRating);

            var movie = await context.Movies.FirstOrDefaultAsync(movie => movie.Id == request.MovieId, cancellationToken);
            var user = await context.Users.FirstOrDefaultAsync(user => user.Id == request.UserId, cancellationToken);
            if (movie is null || user is null)
                return new ReviewWriteResult(ReviewWriteStatus.MissingMovieOrUser);

            var existing = await context.Reviews
                .Where(review => review.MovieId == request.MovieId && review.UserId == request.UserId)
                .OrderBy(review => review.Id).FirstOrDefaultAsync(cancellationToken);
            var review = existing ?? current;
            var created = review is null;
            if (review is null)
            {
                review = mapper.Map<Review>(request);
                context.Reviews.Add(review);
            }
            else
            {
                mapper.Map(request, review);
            }

            review.Movie = movie;
            review.User = user;
            await context.SaveChangesAsync(cancellationToken);
            searchCache.Invalidate();
            logger.LogInformation("Saved review {ReviewId} for movie {MovieId}, user {UserId}; created {Created}",
                review.Id, movie.Id, user.Id, created);
            return new ReviewWriteResult(created ? ReviewWriteStatus.Created : ReviewWriteStatus.Updated, review);
        }, cancellationToken);
}

public enum ReviewWriteStatus
{
    Created,
    Updated,
    NotFound,
    MissingMovieOrUser,
    InvalidRating
}

public sealed record ReviewWriteResult(ReviewWriteStatus Status, Review? Review = null);
