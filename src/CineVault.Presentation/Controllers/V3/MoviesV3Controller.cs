using CineVault.Application.Interfaces;
using Asp.Versioning;
using CineVault.Presentation.Controllers.Binding;
using CineVault.Presentation.Common.Requests;
using CineVault.Presentation.Common.Responses;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using Microsoft.AspNetCore.Mvc;
using CineVault.Application.Omdb;

namespace CineVault.Presentation.Controllers.V3;

// ЛР10, завдання 4. Уніфіковані запити й відповіді Movies v3. Єгор Садковий.
// ЛР11, завдання 4. Мапінг Movies через IMapper із DI. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("Movies")]
[Route("api/v{version:apiVersion}/movies")]
// ЛР17, завдання 5. Контролер працює через контракт Application. Єгор Садковий.
public sealed class MoviesV3Controller(IMovieService service)
    : BaseV3Controller
{
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MovieResponse[]>>> GetAll([FromBody] ApiRequest request)
        => ApiOk(await service.GetAllAsync(), request);

    // ЛР16, завдання 6. Збагачення локального фільму за назвою. Єгор Садковий.
    [HttpPost("{id:int}/get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MovieOmdbResponse>>> GetById(int id, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        return movie is null ? ApiNotFound(request, "Movie not found") : ApiOk(movie, request);
    }

    // ЛР12, завдання 1. Масове створення фільмів v3. Єгор Садковий.
    [HttpPost("bulk")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<List<MovieCreatedResponse>>>> BulkCreate(
        [FromBody] ApiRequest<List<CreateMovieRequest>> request, CancellationToken cancellationToken)
    {
        var input = request.Data!;
        if (input.Count == 0 || input.Any(item => item is null))
        {
            return ApiBadRequest(request, "Supply a non-empty list of movies");
        }

        var created = await service.BulkCreateAsync(input, cancellationToken);
        return ApiCreated(created, request, "Movies created successfully");
    }

    // ЛР13, завдання 9. Деталі фільму та розширений пошук. Єгор Садковий.
    [HttpPost("{id:int}/details")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MovieDetailsResponse>>> GetMovieDetails(int id,
        [FromBody] ApiRequest request, CancellationToken cancellationToken)
    {
        var result = await service.GetMovieDetailsAsync(id, cancellationToken);
        return result is null ? ApiNotFound(request, "Movie not found") : ApiOk(result, request);
    }

    // ЛР15, завдання 1. Отримання статистики фільмів у API v3. Єгор Садковий.
    [HttpGet("statistics")]
    public async Task<ActionResult<ApiResponse<List<MovieStatisticDto>>>> GetStatistics(
        [FromQuery] ApiRequest request, CancellationToken cancellationToken)
        => ApiOk(await service.GetAllStatisticsAsync(cancellationToken), request, "Movie statistics retrieved");

    // ЛР16, завдання 7. Пошук у OMDb і отримання деталей за IMDb ID. Єгор Садковий.
    [HttpGet("omdb-search")]
    [ProducesResponseType<ApiResponse<List<OmdbMovieSearchResponse>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<ApiResponse<List<OmdbMovieSearchResponse>>>> SearchOmdb(
        [FromQuery] OmdbSearchQuery request, CancellationToken cancellationToken)
    {
        var apiRequest = new ApiRequest<OmdbSearchRequest>
        {
            RequestId = request.RequestId ?? HttpContext.TraceIdentifier,
            ClientName = request.ClientName ?? "CineVault",
            Data = request
        };
        try
        {
            var result = await service.SearchOmdbAsync(request.SearchFilter!, request.YearOfRelease, cancellationToken);
            return ApiOk(result, apiRequest, "OMDb search completed");
        }
        catch (OmdbUnavailableException error)
        {
            return Reply<object?>(StatusCodes.Status503ServiceUnavailable, null, apiRequest.RequestId, error.Message);
        }
    }

    // ЛР12, завдання 3. Пошук фільмів v3. Єгор Садковий.
    [HttpPost("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<MovieResponse>>>> SearchMovies(
        [FromBody] ApiRequest<MovieSearchRequest> request, CancellationToken cancellationToken)
        // ЛР14, завдання 1. Кешуємо дані пошуку, а відповідь формуємо для поточного запиту. Єгор Садковий.
        => ApiOk(await service.SearchAsync(request.Data!, request.RequestId,
            cancellationToken), request, "Movies found");

    // ЛР12, завдання 8. Ідентифікатор створеної сутності в data. Єгор Садковий.

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<int>>> Create([FromBody] ApiRequest<MovieRequest> request)
    {
        var id = await service.CreateAsync(request.Data!);
        return ApiCreated(id, request, "Movie created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MovieResponse>>> Update(int id, [FromBody] ApiRequest<MovieRequest> request)
    {
        var movie = await service.UpdateAsync(id, request.Data!);
        return movie is null ? ApiNotFound(request, "Movie not found") : ApiOk(movie, request, "Movie updated");
    }

    // ЛР13, завдання 10. Окремий маршрут перевірки ознаки видалення. Єгор Садковий.
    [HttpPost("{id:int}/deleted-status")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MovieDeletionStatus>>> GetDeletedStatus(int id,
        [FromBody] ApiRequest request, CancellationToken cancellationToken)
    {
        var result = await service.GetDeletionStatusAsync(id, cancellationToken);
        return result is null ? ApiNotFound(request, "Movie not found") : ApiOk(result, request);
    }

    // ЛР12, завдання 7. Масове видалення з попередженнями у відповіді v3. Єгор Садковий.
    [HttpDelete("bulk")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BulkMovieDeleteResponse>>> BulkDelete(
        [FromBody] ApiRequest<List<int>> request, CancellationToken cancellationToken)
    {
        if (request.Data!.Count == 0)
            return ApiBadRequest(request, "Supply a non-empty list of movie IDs");

        return ApiOk(await service.BulkDeleteAsync(request.Data, cancellationToken), request, "Bulk delete completed");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(int id, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
        => await service.DeleteAsync(id, cancellationToken)
            ? ApiOk<object?>(null, request, "Movie deleted")
            : ApiNotFound(request, "Movie not found");
}
