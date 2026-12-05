using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using CineVault.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.Persistence;

// ЛР13, завдання 3. EnsureCreated на окремій демонстраційній базі. Єгор Садковий.
public static class CineVaultDatabaseExtensions
{
    public static string GetCineVaultConnection(this IConfiguration configuration)
    {
        var main = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is missing.");
        if (!configuration.GetValue<bool>("Database:EnsureCreatedDemo"))
            return main;

        var demo = configuration.GetConnectionString("EnsureCreatedDemo")
            ?? throw new InvalidOperationException("EnsureCreatedDemo connection is missing.");
        var demoSettings = new SqlConnectionStringBuilder(demo);
        var mainSettings = new SqlConnectionStringBuilder(main);

        if (!demoSettings.InitialCatalog.Equals("CineVault_LR13_Ensure", StringComparison.OrdinalIgnoreCase)
            || demoSettings.InitialCatalog.Equals(mainSettings.InitialCatalog, StringComparison.OrdinalIgnoreCase)
            || (!string.IsNullOrWhiteSpace(demoSettings.AttachDBFilename)
                && demoSettings.AttachDBFilename.Equals(mainSettings.AttachDBFilename, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("EnsureCreated requires the separate CineVault_LR13_Ensure database.");
        }

        return demo;
    }

    public static async Task EnsureDemoDatabaseAsync(this IServiceProvider services, IConfiguration configuration, ILogger logger)
    {
        if (!configuration.GetValue<bool>("Database:EnsureCreatedDemo"))
            return;

        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CineVaultDbContext>();
        var created = await context.Database.EnsureCreatedAsync();
        logger.LogInformation("EnsureCreated demo database {Database}: schema created = {Created}",
            context.Database.GetDbConnection().Database, created);
    }
}
