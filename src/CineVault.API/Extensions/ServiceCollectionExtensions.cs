using CineVault.API.Data.Entities;
using CineVault.API.Data.Interfaces;
using CineVault.API.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Asp.Versioning;
using CineVault.API.Configurations;
using Microsoft.Extensions.Options;
using Mapster;
using MapsterMapper;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CineVault.API.Extensions;

public static class ServiceCollectionExtensions
{
    // ЛР13, завдання 1. Підключення до SQL Server через конфігурацію. Єгор Садковий.
    public static IServiceCollection AddCineVaultDbContext(
        this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddDbContext<CineVaultDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetCineVaultConnection(), sql => sql.UseCompatibilityLevel(160));

            // ЛР13, завдання 12. SQL та параметри для налагодження в Development. Єгор Садковий.
            if (environment.IsDevelopment() && configuration.GetValue<bool>("Database:LogSql"))
                options.EnableDetailedErrors().EnableSensitiveDataLogging();
        });

        return services;
    }

    public static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();

        return services;
    }

    // ЛР11, завдання 3. Реєстрація спільної конфігурації для Adapt та IMapper. Єгор Садковий.
    public static IServiceCollection AddMapster(this IServiceCollection services, Type assemblyMarker)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(assemblyMarker.Assembly);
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