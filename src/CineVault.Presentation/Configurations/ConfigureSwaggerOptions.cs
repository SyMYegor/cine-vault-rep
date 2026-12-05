using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CineVault.Presentation.Configurations;

// ЛР8 завд 2 і 8. Документи Swagger для версій API
public sealed class ConfigureSwaggerOptions(IServiceProvider provider)
    : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        using var scope = provider.CreateScope();
        var descriptionProvider =
            scope.ServiceProvider.GetRequiredService<IApiVersionDescriptionProvider>();

        foreach (var description in descriptionProvider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = "CineVault API",
                Version = description.ApiVersion.ToString(),
                Description = description.IsDeprecated
                    ? "**DEPRECATED** - This version is deprecated. Use the latest version."
                    : "The current stable version of the API."
            });
        }
    }
}