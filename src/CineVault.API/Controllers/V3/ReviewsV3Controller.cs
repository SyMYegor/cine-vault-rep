using Asp.Versioning;
using CineVault.API.Common.Requests;
using CineVault.API.Common.Responses;
using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineVault.API.Controllers.V3;

// ЛР10, завдання 4. Уніфіковані запити й відповіді Reviews v3. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("Reviews")]
[Route("api/v{version:apiVersion}/reviews")]
public sealed class ReviewsV3Controller(IReviewRepository repository,
    IMovieRepository movies, IUserRepository users) : BaseV3Controller
{
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ReviewResponse[]>>> GetAll([FromBody] ApiRequest request)
    {
        var items = await repository.GetAllWithDetails();
        return ApiOk(items.Select(ReviewResponse.FromEntity).ToArray(), request);
    }

    [HttpPost("{id:int}/get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ReviewResponse>>> GetById(int id, [FromBody] ApiRequest request)
    {
        var review = await repository.GetByIdWithDetails(id);
        return review is null
            ? ApiNotFound(request, "Review not found")
            : ApiOk(ReviewResponse.FromEntity(review), request);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ReviewResponse>>> Create([FromBody] ApiRequest<ReviewRequest> request)
    {
        var input = request.Data!;
        var movie = await movies.GetById(input.MovieId);
        var user = await users.GetById(input.UserId);
        if (movie is null || user is null)
        {
            return ApiBadRequest(request, "Movie or user not found for the review");
        }

        var review = input.ToEntity();
        review.Movie = movie;
        review.User = user;
        await repository.Create(review);
        return ApiCreated(ReviewResponse.FromEntity(review), request, "Review created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ReviewResponse>>> Update(int id, [FromBody] ApiRequest<ReviewRequest> request)
    {
        var review = await repository.GetByIdWithDetails(id);
        if (review is null)
        {
            return ApiNotFound(request, "Review not found");
        }

        var input = request.Data!;
        var movie = await movies.GetById(input.MovieId);
        var user = await users.GetById(input.UserId);
        if (movie is null || user is null)
        {
            return ApiBadRequest(request, "Movie or user not found for the review");
        }

        input.ApplyTo(review);
        review.Movie = movie;
        review.User = user;
        await repository.Update(review);
        return ApiOk(ReviewResponse.FromEntity(review), request, "Review updated");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(int id, [FromBody] ApiRequest request)
    {
        var review = await repository.GetByIdWithDetails(id);
        if (review is null)
        {
            return ApiNotFound(request, "Review not found");
        }

        await repository.Delete(review);
        return ApiOk<object?>(null, request, "Review deleted");
    }
}
