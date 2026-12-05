using CineVault.Infrastructure.Caching;
using Asp.Versioning;
using CineVault.API.Common.Requests;
using CineVault.API.Common.Responses;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using CineVault.API.Services;

namespace CineVault.API.Controllers.V3;

// ЛР10, завдання 4. Уніфіковані запити й відповіді Reviews v3. Єгор Садковий.
// ЛР11, завдання 4. Мапінг Reviews через Adapt. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("Reviews")]
[Route("api/v{version:apiVersion}/reviews")]
public sealed class ReviewsV3Controller(IReviewRepository repository,
    ReviewService service, CineVaultWriteGate writeGate) : BaseV3Controller
{
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ReviewResponse[]>>> GetAll([FromBody] ApiRequest request)
    {
        var items = await repository.GetAllWithDetails();
        return ApiOk(items.Adapt<ReviewResponse[]>(), request);
    }

    [HttpPost("{id:int}/get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ReviewResponse>>> GetById(int id, [FromBody] ApiRequest request)
    {
        var review = await repository.GetByIdWithDetails(id);
        return review is null
            ? ApiNotFound(request, "Review not found")
            : ApiOk(review.Adapt<ReviewResponse>(), request);
    }

    // ЛР14, завдання 2. Список відгуків фільму з розподіленим SQL-кешем. Єгор Садковий.
    [HttpPost("~/api/v{version:apiVersion}/movies/{movieId:int}/reviews")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ReviewResponse[]>>> GetByMovie(int movieId,
        [FromBody] ApiRequest request, CancellationToken cancellationToken)
    {
        var reviews = await service.GetByMovieAsync(movieId, request.RequestId, cancellationToken);
        return reviews is null ? ApiNotFound(request, "Movie not found") : ApiOk(reviews, request);
    }

    // ЛР12, завдання 6. Оновлення наявного відгуку для пари користувач/фільм. Єгор Садковий.
    // ЛР12, завдання 8. Ідентифікатор створеної сутності в data. Єгор Садковий.

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<int>>> Create([FromBody] ApiRequest<ReviewRequest> request,
        CancellationToken cancellationToken)
    {
        var result = await service.SaveAsync(null, request.Data!, cancellationToken);
        if (result.Review is null)
            return ReviewWriteError(result.Status, request);

        var data = result.Review.Id;
        return result.Status == ReviewWriteStatus.Created
            ? ApiCreated(data, request, "Review created")
            : ApiOk(data, request, "Review updated");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ReviewResponse>>> Update(int id,
        [FromBody] ApiRequest<ReviewRequest> request, CancellationToken cancellationToken)
    {
        var result = await service.SaveAsync(id, request.Data!, cancellationToken);
        return result.Review is null
            ? ReviewWriteError(result.Status, request)
            : ApiOk(result.Review.Adapt<ReviewResponse>(), request, "Review updated");
    }

    private static ObjectResult ReviewWriteError(ReviewWriteStatus status, ApiRequest request)
        => status switch
        {
            ReviewWriteStatus.NotFound => ApiNotFound(request, "Review not found"),
            ReviewWriteStatus.InvalidRating => ApiBadRequest(request, "Rating must be between 1 and 10"),
            _ => ApiBadRequest(request, "Movie or user not found for the review")
        };

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public Task<ActionResult<ApiResponse<object?>>> Delete(int id, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
        => writeGate.RunAsync<ActionResult<ApiResponse<object?>>>(async () =>
        {
            var review = await repository.GetByIdWithDetails(id);
            if (review is null)
            {
                return ApiNotFound(request, "Review not found");
            }

            await repository.Delete(review);
            return ApiOk<object?>(null, request, "Review deleted");
        }, cancellationToken);
}
