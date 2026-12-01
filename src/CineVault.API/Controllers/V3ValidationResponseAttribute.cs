using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CineVault.API.Controllers;

// ЛР10, завдання 3. Уніфікація автоматичних помилок валідації v3. Єгор Садковий.
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
internal sealed class V3ValidationResponseAttribute : Attribute,
    IAsyncResourceFilter, IAsyncAlwaysRunResultFilter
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

    private static async Task<string?> ReadRequestIdAsync(HttpRequest request)
    {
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
