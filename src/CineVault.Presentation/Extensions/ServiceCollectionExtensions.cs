using CineVault.Domain.Entities;
using Asp.Versioning;
using CineVault.Presentation.Configurations;
using Microsoft.Extensions.Options;
using Mapster;
using MapsterMapper;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CineVault.Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    // ЛР11, завдання 3. Реєстрація спільної конфігурації для Adapt та IMapper. Єгор Садковий.
    public static IServiceCollection AddMapster(this IServiceCollection services, params Type[] assemblyMarkers)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(assemblyMarkers.Select(marker => marker.Assembly).ToArray());
        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();
        return services;
    }

    // ЛР8 завд 3. Версія з URL і групи API Explorer
    public static IServiceCollection AddApiVersioningWithApiExplorer(
        this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.ReportApiVersions = true;
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
        .AddMvc()
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        return services;
    }

    // ЛР8 завд 3. Реєстрація Swagger з окремими версіями
    public static IServiceCollection AddSwaggerWithOptions(
        this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options => options.DocumentFilter<CommentLikeSecurityDocumentFilter>());
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>,
            ConfigureSwaggerOptions>();

        return services;
    }
}