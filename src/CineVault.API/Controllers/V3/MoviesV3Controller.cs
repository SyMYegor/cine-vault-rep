using Asp.Versioning;
using CineVault.API.Common.Requests;
using CineVault.API.Common.Responses;
using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineVault.API.Controllers.V3;

// ЛР10, завдання 4. Уніфіковані запити й відповіді Movies v3. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("Movies")]
[Route("api/v{version:apiVersion}/movies")]
public sealed class MoviesV3Controller(IMovieRepository repository) : BaseV3Controller
{
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<MovieResponse[]>>> GetAll([FromBody] ApiRequest request)
    {
        var items = await repository.GetAll();
        return ApiOk(items.Select(MovieResponse.FromEntity).ToArray(), request);
    }

    [HttpPost("{id:int}/get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MovieResponse>>> GetById(int id, [FromBody] ApiRequest request)
    {
        var movie = await repository.GetById(id);
        return movie is null
            ? ApiNotFound(request, "Movie not found")
            : ApiOk(MovieResponse.FromEntity(movie), request);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<MovieResponse>>> Create([FromBody] ApiRequest<MovieRequest> request)
    {
        var input = request.Data!;
        var movie = input.ToEntity();
        await repository.Create(movie);
        return ApiCreated(MovieResponse.FromEntity(movie), request, "Movie created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MovieResponse>>> Update(int id, [FromBody] ApiRequest<MovieRequest> request)
    {
        var movie = await repository.GetById(id);
        if (movie is null)
        {
            return ApiNotFound(request, "Movie not found");
        }

        var input = request.Data!;
        input.ApplyTo(movie);
        await repository.Update(movie);
        return ApiOk(MovieResponse.FromEntity(movie), request, "Movie updated");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(int id, [FromBody] ApiRequest request)
    {
        var movie = await repository.GetById(id);
        if (movie is null)
        {
            return ApiNotFound(request, "Movie not found");
        }

        await repository.Delete(movie);
        return ApiOk<object?>(null, request, "Movie deleted");
    }
}
