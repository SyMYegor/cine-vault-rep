using Asp.Versioning;
using CineVault.Presentation.Common.Requests;
using CineVault.Presentation.Common.Responses;
using Microsoft.AspNetCore.Mvc;
using Mapster;

namespace CineVault.Presentation.Controllers.V3;

// ЛР10, завдання 4. Середовище застосунку у відповіді v3. Єгор Садковий.
// ЛР11, завдання 4. Мапінг даних середовища AppInfo. Єгор Садковий.
[ApiVersion(3.0)]
[ControllerName("AppInfo")]
[Route("api/v{version:apiVersion}/appinfo")]
public sealed class AppInfoV3Controller(IWebHostEnvironment environment) : BaseV3Controller
{
    [HttpPost("environment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<EnvironmentV3Response>> GetEnvironment([FromBody] ApiRequest request)
        => ApiOk(environment.Adapt<IWebHostEnvironment, EnvironmentV3Response>(), request);
}

public sealed record EnvironmentV3Response(string Environment, string ApiVersion);
