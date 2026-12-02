using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CineVault.API.Data.Entities;

// ЛР13, завдання 2. Створення контексту для команд міграції EF Core. Єгор Садковий.
public sealed class CineVaultDbContextFactory : IDesignTimeDbContextFactory<CineVaultDbContext>
{
    public CineVaultDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();
        var connection = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is missing.");

        var options = new DbContextOptionsBuilder<CineVaultDbContext>()
            .UseSqlServer(connection, sql => sql.UseCompatibilityLevel(160))
            .Options;
        return new CineVaultDbContext(options);
    }
}
