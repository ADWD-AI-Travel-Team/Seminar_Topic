using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Check that the API is running")]
    public IActionResult Get()
    {
        return Ok(new { status = "ok" });
    }
}
