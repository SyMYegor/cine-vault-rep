using Asp.Versioning.ApiExplorer;

namespace CineVault.Presentation.Extensions;

// ЛР8 завд 4. Перемикач версій у Swagger UI
public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseSwaggerWithOptions(
        this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            var provider =
                app.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();

            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    $"CineVault API {description.GroupName.ToUpperInvariant()}");
            }

            // ЛР12, завдання 5. Swagger показує відповідь 401 і використовує власну кнопку Authorize. Єгор Садковий.
            options.UseRequestInterceptor("function (request) { " +
                "if (request.url.includes('/api/v3/comments/') && request.url.endsWith('/like')) " +
                "request.credentials = 'omit'; return request; }");
        });

        return app;
    }
}