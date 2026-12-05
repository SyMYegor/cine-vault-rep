using Asp.Versioning;
using CineVault.API.Common.Requests;
using CineVault.API.Common.Responses;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineVault.API.Controllers.V3;

// ЛР13, завдання 5. Уніфіковані запити й відповіді Actors v3. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("Actors")]
[Route("api/v{version:apiVersion}/actors")]
public sealed class ActorsV3Controller(ActorService service) : BaseV3Controller
{
    [HttpPost("list")]
    public async Task<ActionResult<ApiResponse<PagedResult<ActorResponse>>>> List(
        [FromBody] ApiRequest<ActorPageRequest> request, CancellationToken cancellationToken)
        => ApiOk(await service.ListAsync(request.Data!, cancellationToken), request);

    [HttpPost("{id:int}/get")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ActorResponse>>> GetById(int id, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
    {
        var actor = await service.GetAsync(id, cancellationToken);
        return actor is null ? ApiNotFound(request, "Actor not found") : ApiOk(actor, request);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<int>>> Create([FromBody] ApiRequest<ActorRequest> request,
        CancellationToken cancellationToken)
    {
        var created = await service.CreateManyAsync([request.Data!], cancellationToken);
        return created is null ? ApiBadRequest(request, "One or more movies were not found")
            : ApiCreated(created[0].Id, request, "Actor created");
    }

    [HttpPost("bulk")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<List<ActorCreatedResponse>>>> BulkCreate(
        [FromBody] ApiRequest<List<ActorRequest>> request, CancellationToken cancellationToken)
    {
        if (request.Data!.Count == 0 || request.Data.Any(actor => actor is null))
            return ApiBadRequest(request, "Supply a non-empty list of actors");

        var created = await service.CreateManyAsync(request.Data, cancellationToken);
        return created is null ? ApiBadRequest(request, "One or more movies were not found")
            : ApiCreated(created, request, "Actors created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<int>>> Update(int id, [FromBody] ApiRequest<ActorRequest> request,
        CancellationToken cancellationToken)
    {
        var updated = await service.UpdateAsync(id, request.Data!, cancellationToken);
        if (!updated.Found)
            return ApiNotFound(request, "Actor not found");
        return updated.MoviesExist ? ApiOk(id, request, "Actor updated")
            : ApiBadRequest(request, "One or more movies were not found");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(int id, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
        => await service.DeleteAsync(id, cancellationToken)
            ? ApiOk<object?>(null, request, "Actor deleted") : ApiNotFound(request, "Actor not found");
}
