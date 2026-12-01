using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace CineVault.API.Controllers;

// Основа ЛР10. Маршрути v1 з ЛР8. Єгор Садковий.
[ApiVersion(1.0, Deprecated = true)]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
[Route("api/[controller]/[action]")]
public sealed class ReviewsController : ControllerBase
{
    private readonly IReviewRepository reviewRepository;

    // ЛР9, завдання 3. Структуроване логування ідентифікаторів. Єгор Садковий.
    private readonly ILogger<ReviewsController> logger;

    public ReviewsController(
        IReviewRepository reviewRepository,
        ILogger<ReviewsController> logger)
    {
        this.reviewRepository = reviewRepository;
        this.logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewResponse>>> GetReviews()
    {
        var reviews = await this.reviewRepository.GetAllWithDetails();

        var responses = reviews.Select(ReviewResponse.FromEntity);

        return base.Ok(responses);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewResponse>> GetReviewById(int id)
    {
        this.logger.LogInformation("Review {ReviewId} requested.", id);

        var review = await this.reviewRepository.GetByIdWithDetails(id);

        if (review is null)
        {
            return base.NotFound();
        }

        return base.Ok(ReviewResponse.FromEntity(review));
    }

    [HttpPost]
    public async Task<ActionResult> CreateReview(ReviewRequest request)
    {
        var review = request.ToEntity();

        await this.reviewRepository.Create(review);
        this.logger.LogInformation(
            "Review {ReviewId} created for movie {MovieId} by user {UserId}.",
            review.Id, review.MovieId, review.UserId);

        return base.Created();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateReview(int id, ReviewRequest request)
    {
        var review = await this.reviewRepository.GetByIdWithDetails(id);

        if (review is null)
        {
            return base.NotFound();
        }

        request.ApplyTo(review);

        await this.reviewRepository.Update(review);

        return base.Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteReview(int id)
    {
        var review = await this.reviewRepository.GetByIdWithDetails(id);

        if (review is null)
        {
            return base.NotFound();
        }

        await this.reviewRepository.Delete(review);

        return base.NoContent();
    }
}