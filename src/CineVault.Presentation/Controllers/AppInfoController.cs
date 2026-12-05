using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace CineVault.Presentation.Controllers;

// ЛР8 завд 7 і 8. Дві версії методів AppInfo
[ApiController]
[ApiVersion(1.0, Deprecated = true)]
[ApiVersion(2.0)]
[Route("api/v{version:apiVersion}/appinfo")]
public sealed class AppInfoController(
    IWebHostEnvironment environment,
    ILogger<AppInfoController> logger) : ControllerBase
{
    [HttpGet("environment")]
    [HttpGet("/api/environment")]
    [HttpGet("/api/appinfo/environment")]
    [MapToApiVersion(1.0)]
    public ActionResult<string> GetEnvironment()
    {
        // ЛР9, завдання 3. Назва поточного середовища. Єгор Садковий.
        logger.LogInformation("Environment {EnvironmentName} requested.", environment.EnvironmentName);
        return Ok(environment.EnvironmentName);
    }

    [HttpGet("environment")]
    [MapToApiVersion(2.0)]
    public IActionResult GetEnvironmentV2()
    {
        return Ok(new
        {
            environment = environment.EnvironmentName,
            apiVersion = "2.0"
        });
    }
}