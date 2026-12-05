using CineVault.Application.Interfaces;
using CineVault.Application.Omdb;
using CineVault.Domain.Interfaces;
using CineVault.Infrastructure.BackgroundServices;
using CineVault.Infrastructure.Caching;
using CineVault.Infrastructure.ExternalServices;
using CineVault.Infrastructure.Persistence;
using CineVault.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Polly;

namespace CineVault.Infrastructure;

// ЛР17, завдання 4. Реєстрація реалізацій контрактів і фонових процесів. Єгор Садковий.
public static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddCineVaultDbContext(configuration, environment);
        services.AddRepositories();
        services.AddScoped<CineVaultStore>();
        services.AddScoped<IMovieData>(provider => provider.GetRequiredService<CineVaultStore>());
        services.AddScoped<IUserData>(provider => provider.GetRequiredService<CineVaultStore>());
        services.AddScoped<IReviewData>(provider => provider.GetRequiredService<CineVaultStore>());
        services.AddScoped<IActorData>(provider => provider.GetRequiredService<CineVaultStore>());
        services.AddScoped<ICommentData>(provider => provider.GetRequiredService<CineVaultStore>());
        services.AddSingleton<CineVaultWriteGate>();
        services.AddSingleton<ICineVaultWriteGate>(provider => provider.GetRequiredService<CineVaultWriteGate>());
        // ЛР16, завдання 3. Іменований HttpClient та одна повторна спроба через Polly. Єгор Садковий.
        services.AddHttpClient("Omdb", client =>
        {
            client.BaseAddress = new Uri(configuration["Omdb:BaseUrl"]!);
            client.Timeout = TimeSpan.FromSeconds(12);
        })
        .RemoveAllLoggers()
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
        .AddTransientHttpErrorPolicy(policy => policy.WaitAndRetryAsync(1,
            _ => TimeSpan.FromMilliseconds(300), (outcome, _) => outcome.Result?.Dispose()))
        .AddTypedClient<IOmdbService, OmdbService>();
        // ЛР15, завдання 1. Реєстрація служби статистики фільмів. Єгор Садковий.
        services.AddHostedService<MovieStatsUpdaterService>();
        // ЛР15, завдання 2. Реєстрація служби очищення фільмів. Єгор Садковий.
        services.AddHostedService<OldMoviesCleanerService>();
        // ЛР14, завдання 1. Реєстрація кешу пошуку в пам'яті процесу. Єгор Садковий.
        services.AddMemoryCache();
        services.AddSingleton<MovieSearchCache>();

        // ЛР14, завдання 2. Розподілений кеш у таблиці dbo.CacheTable на SQL Server. Єгор Садковий.
        services.AddDistributedSqlServerCache(options =>
        {
            options.ConnectionString = configuration.GetCineVaultConnection();
            options.SchemaName = "dbo";
            options.TableName = "CacheTable";
        });
        services.AddSingleton<MovieReviewsCache>();
        services.AddSingleton<IMovieSearchCache>(provider => provider.GetRequiredService<MovieSearchCache>());
        services.AddSingleton<IMovieReviewsCache>(provider => provider.GetRequiredService<MovieReviewsCache>());
        return services;
    }

    // ЛР13, завдання 1. Підключення до SQL Server через конфігурацію. Єгор Садковий.
    private static IServiceCollection AddCineVaultDbContext(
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

    private static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();

        return services;
    }
}
