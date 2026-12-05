using CineVault.Application.Interfaces;
using Asp.Versioning;
using CineVault.Presentation.Common.Requests;
using CineVault.Presentation.Common.Responses;
using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using CineVault.Presentation.Configurations;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace CineVault.Presentation.Controllers.V3;

// ЛР12, завдання 4. CRUD коментарів з уніфікованими відповідями v3. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("Comments")]
[Route("api/v{version:apiVersion}/comments")]
// ЛР17, завдання 5. Контролер працює через контракт Application. Єгор Садковий.
public sealed class CommentsV3Controller(ICommentService service, IMapper mapper) : BaseV3Controller
{
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<CommentResponse>>>> GetAll([FromBody] ApiRequest request,
        CancellationToken cancellationToken)
        => ApiOk(mapper.Map<List<CommentResponse>>(await service.GetAllAsync(cancellationToken)), request);

    [HttpPost("{id:int}/get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CommentResponse>>> GetById(int id, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
    {
        var comment = await service.GetByIdAsync(id, cancellationToken);
        return comment is null
            ? ApiNotFound(request, "Comment not found")
            : ApiOk(mapper.Map<CommentResponse>(comment), request);
    }

    // ЛР12, завдання 8. Ідентифікатор створеної сутності в data. Єгор Садковий.

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        [FromBody] ApiRequest<CreateCommentRequest> request, CancellationToken cancellationToken)
    {
        var comment = await service.CreateAsync(request.Data!, cancellationToken);
        return comment is null
            ? ApiBadRequest(request, "Review or user not found for the comment")
            : ApiCreated(comment.Id, request, "Comment created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CommentResponse>>> Update(int id,
        [FromBody] ApiRequest<UpdateCommentRequest> request, CancellationToken cancellationToken)
    {
        var comment = await service.UpdateAsync(id, request.Data!, cancellationToken);
        return comment is null
            ? ApiNotFound(request, "Comment not found")
            : ApiOk(mapper.Map<CommentResponse>(comment), request, "Comment updated");
    }

    // ЛР12, завдання 5. Лайк доступний лише після перевірки зареєстрованого користувача. Єгор Садковий.
    [HttpPost("{commentId:int}/like")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<int>>> Like(int commentId, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
    {
        var auth = await HttpContext.AuthenticateAsync(RegisteredUserAuthenticationHandler.SchemeName);
        if (!auth.Succeeded || !int.TryParse(auth.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            Response.Headers.WWWAuthenticate = "Basic realm=\"CineVault\", charset=\"UTF-8\"";
            return Reply<object?>(StatusCodes.Status401Unauthorized, null, request.RequestId,
                "Registered user authentication required");
        }

        var result = await service.LikeAsync(commentId, userId, cancellationToken);
        return result.Id is not int id
            ? ApiNotFound(request, "Comment or user not found")
            : result.Created ? ApiCreated(id, request, "Comment liked") : ApiOk(id, request, "Comment already liked");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(int id, [FromBody] ApiRequest request,
        CancellationToken cancellationToken)
        => await service.DeleteAsync(id, cancellationToken)
            ? ApiOk<object?>(null, request, "Comment deleted")
            : ApiNotFound(request, "Comment not found");
}
