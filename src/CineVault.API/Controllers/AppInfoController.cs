using System.Data.Common;
using CineVault.API.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CineVault.API.Controllers;

[ApiController]
[Route("api/appinfo")]
public sealed class AppInfoController(
    IHostEnvironment environment,
    IConfiguration configuration,
    ILogger<AppInfoController> logger,
    CineVaultDbContext db) : ControllerBase
{
    // ЛР7 завдання 7 і 10. Обидві адреси з умови роботи
    [HttpGet("environment")]
    [HttpGet("/api/environment")]
    public IActionResult GetEnvironment()
        => Ok(new { environment = environment.EnvironmentName });

    // ЛР7 завдання 3 і 10. Перевірка завантаженої конфігурації
    [HttpGet("configuration")]
    public IActionResult GetConfiguration()
    {
        var settings = new DbConnectionStringBuilder
        {
            ConnectionString = configuration.GetConnectionString(
                "DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is not configured.")
        };

        return Ok(new
        {
            environment = environment.EnvironmentName,
            configurationMarker = configuration["EnvironmentMarker"],
            server = settings["Server"],
            database = settings["Database"],
            userId = settings["User Id"],
            databaseProvider = db.Database.ProviderName,
            defaultLogLevel = configuration["Logging:LogLevel:Default"]
        });
    }

    // ЛР7 завдання 5 і 10. Перевірка фактичної фільтрації логів
    [HttpGet("logs")]
    public IActionResult TestLogs()
    {
        logger.LogDebug("LR7 DEBUG: {Environment}",
            environment.EnvironmentName);
        logger.LogInformation("LR7 INFORMATION: {Environment}",
            environment.EnvironmentName);
        logger.LogWarning("LR7 WARNING: {Environment}",
            environment.EnvironmentName);

        return Ok(new
        {
            environment = environment.EnvironmentName,
            debugEnabled = logger.IsEnabled(LogLevel.Debug),
            informationEnabled = logger.IsEnabled(LogLevel.Information),
            warningEnabled = logger.IsEnabled(LogLevel.Warning)
        });
    }

    // ЛР7 завдання 9 і 10. Контрольний виняток для перевірки сторінки
    [HttpGet("test-error")]
    public IActionResult TestError()
        => throw new InvalidOperationException(
            "LR7: контрольна помилка для перевірки середовища.");
}