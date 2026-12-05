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

// ЛР10, завдання 4. Уніфіковані запити й відповіді Users v3. Єгор Садковий.
// ЛР11, завдання 4. Мапінг Users через Adapt. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("Users")]
[Route("api/v{version:apiVersion}/users")]
public sealed class UsersV3Controller(IUserRepository repository, UserService service, CineVaultWriteGate writeGate) : BaseV3Controller
{
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<UserResponse[]>>> GetAll([FromBody] ApiRequest request)
    {
        var items = await repository.GetAll();
        return ApiOk(items.Adapt<UserResponse[]>(), request);
    }

    [HttpPost("{id:int}/get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> GetById(int id, [FromBody] ApiRequest request)
    {
        var user = await repository.GetById(id);
        return user is null
            ? ApiNotFound(request, "User not found")
            : ApiOk(user.Adapt<UserResponse>(), request);
    }

    // ЛР12, завдання 2. Пошук користувачів v3. Єгор Садковий.
    // ЛР13, завдання 9. Статистика користувача v3. Єгор Садковий.
    [HttpPost("{id:int}/stats")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserStatsResponse>>> GetUserStats(int id,
        [FromBody] ApiRequest request, CancellationToken cancellationToken)
    {
        var result = await service.GetUserStatsAsync(id, cancellationToken);
        return result is null ? ApiNotFound(request, "User not found") : ApiOk(result, request);
    }

    [HttpPost("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<UserSearchResponse>>>> Search(
        [FromBody] ApiRequest<UserSearchRequest> request, CancellationToken cancellationToken)
        => ApiOk(await service.SearchAsync(request.Data!, cancellationToken), request, "Users found");

    // ЛР12, завдання 8. Ідентифікатор створеної сутності в data. Єгор Садковий.

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<int>>> Create([FromBody] ApiRequest<UserRequest> request)
    {
        var input = request.Data!;
        var user = input.Adapt<User>();
        await repository.Create(user);
        return ApiCreated(user.Id, request, "User created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Update(int id, [FromBody] ApiRequest<UserRequest> request)
    {
        var user = await repository.GetById(id);
        if (user is null)
        {
            return ApiNotFound(request, "User not found");
        }

        var input = request.Data!;
        input.Adapt(user);
        await repository.Update(user);
        return ApiOk(user.Adapt<UserResponse>(), request, "User updated");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public Task<ActionResult<ApiResponse<object?>>> Delete(int id, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
        => writeGate.RunAsync<ActionResult<ApiResponse<object?>>>(async () =>
        {
            var user = await repository.GetById(id);
            if (user is null)
            {
                return ApiNotFound(request, "User not found");
            }

            await repository.Delete(user);
            return ApiOk<object?>(null, request, "User deleted");
        }, cancellationToken);
}
