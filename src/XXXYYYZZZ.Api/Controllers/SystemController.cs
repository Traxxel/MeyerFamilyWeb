using XXXYYYZZZ.Shared.System;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace XXXYYYZZZ.Api.Controllers;

[ApiController]
[Route("api/system")]
public sealed class SystemController : ControllerBase
{
    [HttpGet("info")]
    [ProducesResponseType<AppInfoResponse>(StatusCodes.Status200OK)]
    public ActionResult<AppInfoResponse> GetInfo()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0";

        return Ok(new AppInfoResponse
        {
            ApplicationName = "XXXYYYZZZ.Api",
            EnvironmentName = HttpContext.RequestServices
                .GetRequiredService<IWebHostEnvironment>()
                .EnvironmentName,
            ServerTimeUtc = DateTimeOffset.UtcNow,
            Version = version
        });
    }
}
