using Microsoft.AspNetCore.Mvc;

namespace CineVault.API.Controllers;

// Завдання 7, 10. Отримання середовища. Єгор Садковий.
[ApiController]
public sealed class AppInfoController(
    IWebHostEnvironment environment,
    ILogger<AppInfoController> logger) : ControllerBase
{
    [HttpGet("/api/environment")]
    [HttpGet("/api/appinfo/environment")]
    public ActionResult<string> GetEnvironment()
    {
        // ЛР9, завдання 3. Назва поточного середовища. Єгор Садковий.
        logger.LogInformation("Environment {EnvironmentName} requested.", environment.EnvironmentName);
        return Ok(environment.EnvironmentName);
    }
}