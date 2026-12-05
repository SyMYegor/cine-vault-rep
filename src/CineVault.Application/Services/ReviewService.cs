using Mapster;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace CineVault.Application.Services;

// ЛР17, завдання 3. Прикладні операції через контракти доступу до даних. Єгор Садковий.
public sealed class ReviewService(IReviewRepository repository, IReviewData data, IMapper mapper,
    ICineVaultWriteGate writeGate, ILogger<ReviewService> logger, IMovieSearchCache searchCache,
    IMovieReviewsCache reviewsCache) : IReviewService
{
    public async Task<ReviewResponse[]> GetAllAsync()
        => (await repository.GetAllWithDetails()).Adapt<ReviewResponse[]>();

    public async Task<ReviewResponse?> GetByIdAsync(int id)
        => (await repository.GetByIdWithDetails(id))?.Adapt<ReviewResponse>();

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var review = await repository.GetByIdWithDetails(id);
            if (review is null)
                return false;

            await repository.Delete(review);
            return true;
        }, cancellationToken);

    // ЛР14, завдання 2. Отримання відгуків конкретного фільму через кеш. Єгор Садковий.
    public Task<ReviewResponse[]?> GetByMovieAsync(int movieId, string? requestId,
        CancellationToken cancellationToken)
        => reviewsCache.GetOrLoadAsync(movieId, data.LoadByMovieAsync, requestId, cancellationToken);

    public Task<ReviewWriteResult> SaveAsync(int? id, ReviewRequest request, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            Review? current = null;
            if (id is int reviewId)
            {
                current = await data.FindReviewAsync(reviewId, cancellationToken);
                if (current is null)
                    return new ReviewWriteResult(ReviewWriteStatus.NotFound);
            }

            if (request.Rating is < 1 or > 10)
                return new ReviewWriteResult(ReviewWriteStatus.InvalidRating);

            var movie = await data.FindMovieAsync(request.MovieId, cancellationToken);
            var user = await data.FindUserAsync(request.UserId, cancellationToken);
            if (movie is null || user is null)
                return new ReviewWriteResult(ReviewWriteStatus.MissingMovieOrUser);

            var existing = await data.FindReviewForUserAsync(request.MovieId, request.UserId, cancellationToken);
            var review = existing ?? current;
            var created = review is null;
            var previousMovieId = review?.MovieId;
            if (review is null)
            {
                review = mapper.Map<Review>(request);
                data.AddReview(review);
            }
            else
            {
                mapper.Map(request, review);
            }

            review.Movie = movie;
            review.User = user;
            await data.SaveChangesAsync(cancellationToken);
            searchCache.Invalidate();
            await reviewsCache.InvalidateAsync(previousMovieId ?? review.MovieId, review.MovieId);
            logger.LogInformation("Saved review {ReviewId} for movie {MovieId}, user {UserId}; created {Created}",
                review.Id, movie.Id, user.Id, created);
            return new ReviewWriteResult(created ? ReviewWriteStatus.Created : ReviewWriteStatus.Updated, review.Adapt<ReviewResponse>());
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

public sealed record ReviewWriteResult(ReviewWriteStatus Status, ReviewResponse? Review = null);
