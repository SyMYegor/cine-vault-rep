using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CineVault.Presentation.Configurations;

// ЛР12, завдання 5. Авторизація в Swagger для маршруту лайків. Єгор Садковий.
public sealed class CommentLikeSecurityDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument document, DocumentFilterContext context)
    {
        const string route = "/api/v3/comments/{commentId}/like";
        if (!document.Paths.TryGetValue(route, out var path) || path.Operations == null
            || !path.Operations.TryGetValue(HttpMethod.Post, out var operation))
        {
            return;
        }

        const string scheme = RegisteredUserAuthenticationHandler.SchemeName;
        document.AddComponent(scheme, new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "basic" });
        operation.Security =
        [
            new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(scheme, document)] = [] }
        ];
    }
}
