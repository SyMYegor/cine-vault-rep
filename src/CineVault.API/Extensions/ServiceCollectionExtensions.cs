using System.Data.Common;
using CineVault.API.Data.Entities;
using CineVault.API.Data.Interfaces;
using CineVault.API.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Extensions;

public static class ServiceCollectionExtensions
{
    // ЛР7 завдання 3. Використання DefaultConnection активного середовища
    public static IServiceCollection AddCineVaultDbContext(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(
            "DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection is not configured.");

        var settings = new DbConnectionStringBuilder
        {
            ConnectionString = connectionString
        };
        var databaseName = settings["Database"].ToString();

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException(
                "Database name is not configured.");
        }

        // Логічні рядки з умови. БД залишається InMemory
        services.AddDbContext<CineVaultDbContext>(options =>
            options.UseInMemoryDatabase(databaseName));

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
}