using Asp.Versioning;
using CineVault.API.Common.Requests;
using CineVault.API.Common.Responses;
using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineVault.API.Controllers.V3;

// ЛР10, завдання 4. Уніфіковані запити й відповіді Users v3. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("Users")]
[Route("api/v{version:apiVersion}/users")]
public sealed class UsersV3Controller(IUserRepository repository) : BaseV3Controller
{
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<UserResponse[]>>> GetAll([FromBody] ApiRequest request)
    {
        var items = await repository.GetAll();
        return ApiOk(items.Select(UserResponse.FromEntity).ToArray(), request);
    }

    [HttpPost("{id:int}/get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> GetById(int id, [FromBody] ApiRequest request)
    {
        var user = await repository.GetById(id);
        return user is null
            ? ApiNotFound(request, "User not found")
            : ApiOk(UserResponse.FromEntity(user), request);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Create([FromBody] ApiRequest<UserRequest> request)
    {
        var input = request.Data!;
        var user = input.ToEntity();
        await repository.Create(user);
        return ApiCreated(UserResponse.FromEntity(user), request, "User created");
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
        input.ApplyTo(user);
        await repository.Update(user);
        return ApiOk(UserResponse.FromEntity(user), request, "User updated");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(int id, [FromBody] ApiRequest request)
    {
        var user = await repository.GetById(id);
        if (user is null)
        {
            return ApiNotFound(request, "User not found");
        }

        await repository.Delete(user);
        return ApiOk<object?>(null, request, "User deleted");
    }
}
