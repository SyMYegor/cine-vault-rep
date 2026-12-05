using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Presentation.Controllers;

// ЛР10, завдання 3. Уніфікація автоматичних помилок валідації v3. Єгор Садковий.
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
internal sealed class V3ValidationResponseAttribute : Attribute,
    IAsyncResourceFilter, IAsyncAlwaysRunResultFilter, IAsyncExceptionFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context,
        ResourceExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        if (request.HasJsonContentType())
        {
            request.EnableBuffering();
        }

        await next();
    }

    public async Task OnResultExecutionAsync(ResultExecutingContext context,
        ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult { Value: ProblemDetails problem } result &&
            (result.StatusCode ?? problem.Status) is int statusCode && statusCode >= 400)
        {
            var requestId = await ReadRequestIdAsync(context.HttpContext.Request);
            var metadata = problem is ValidationProblemDetails validation
                ? new Dictionary<string, object> { ["errors"] = validation.Errors }
                : null;

            context.Result = BaseV3Controller.Reply<object?>(statusCode, null, requestId,
                problem.Title ?? "Request failed", metadata);
        }

        await next();
    }

    // ЛР13, завдання 11. Уніфіковані відповіді на порушення обмежень SQL Server. Єгор Садковий.
    public async Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.Exception is not DbUpdateException { InnerException: SqlException sql })
            return;

        var (status, message) = sql.Number switch
        {
            2601 or 2627 => (StatusCodes.Status409Conflict, "A record with the same unique key already exists"),
            547 => (StatusCodes.Status409Conflict, "A database relationship constraint was violated"),
            2628 or 8152 => (StatusCodes.Status400BadRequest, "A text field exceeds its allowed length"),
            _ => (0, string.Empty)
        };
        if (status == 0)
            return;

        var requestId = await ReadRequestIdAsync(context.HttpContext.Request);
        context.Result = BaseV3Controller.Reply<object?>(status, null, requestId, message);
        context.ExceptionHandled = true;
    }

    private static async Task<string?> ReadRequestIdAsync(HttpRequest request)
    {
        // ЛР16, завдання 7. Ідентифікатор GET-запиту в помилці валідації. Єгор Садковий.
        if (HttpMethods.IsGet(request.Method))
            return request.Query["requestId"].FirstOrDefault() ?? request.HttpContext.TraceIdentifier;

        if (!request.HasJsonContentType() || !request.Body.CanSeek)
        {
            return null;
        }

        var position = request.Body.Position;
        try
        {
            request.Body.Position = 0;
            using var document = await JsonDocument.ParseAsync(request.Body,
                cancellationToken: request.HttpContext.RequestAborted);
            return document.RootElement.ValueKind == JsonValueKind.Object
                ? document.RootElement.EnumerateObject()
                    .Where(property => property.Name.Equals("requestId", StringComparison.OrdinalIgnoreCase)
                        && property.Value.ValueKind == JsonValueKind.String)
                    .Select(property => property.Value.GetString()).LastOrDefault()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
        finally
        {
            request.Body.Position = position;
        }
    }
}
