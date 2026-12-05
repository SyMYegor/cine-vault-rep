using CineVault.Presentation.Common.Requests;
using CineVault.Presentation.Common.Responses;
using Microsoft.AspNetCore.Mvc;

namespace CineVault.Presentation.Controllers;

// ЛР10, завдання 3. Єдиний формат успіху та помилок v3. Єгор Садковий.
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ApiResponse<object>>(StatusCodes.Status400BadRequest)]
[ProducesResponseType<ApiResponse<object>>(StatusCodes.Status415UnsupportedMediaType)]
[ProducesResponseType<ApiResponse<object>>(StatusCodes.Status409Conflict)]
[V3ValidationResponse]
public abstract class BaseV3Controller : ControllerBase
{
    protected static ObjectResult ApiOk<T>(T data, ApiRequest request, string message = "Success")
        => Reply(StatusCodes.Status200OK, data, request.RequestId, message);

    protected static ObjectResult ApiCreated<T>(T data, ApiRequest request, string message)
        => Reply(StatusCodes.Status201Created, data, request.RequestId, message);

    protected static ObjectResult ApiBadRequest(ApiRequest request, string message)
        => Reply<object?>(StatusCodes.Status400BadRequest, null, request.RequestId, message);

    protected static ObjectResult ApiNotFound(ApiRequest request, string message)
        => Reply<object?>(StatusCodes.Status404NotFound, null, request.RequestId, message);

    internal static ObjectResult Reply<T>(int statusCode, T data, string? requestId,
        string message, Dictionary<string, object>? metadata = null)
        => new(new ApiResponse<T>
        {
            Success = statusCode is >= 200 and < 300,
            Message = message,
            RequestId = requestId ?? string.Empty,
            StatusCode = statusCode,
            Data = data,
            Metadata = metadata
        })
        {
            StatusCode = statusCode
        };
}
