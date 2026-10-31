using Microsoft.AspNetCore.Mvc;

namespace CineVault.API.Controllers;

// Завдання 7, 10. Отримання середовища. Єгор Садковий.
[ApiController]
public sealed class AppInfoController(
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpGet("/api/environment")]
    [HttpGet("/api/appinfo/environment")]
    public ActionResult<string> GetEnvironment()
    {
        return Ok(environment.EnvironmentName);
    }
}