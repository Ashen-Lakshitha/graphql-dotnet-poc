using Microsoft.AspNetCore.Mvc;

namespace GraphQL_POC.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok", service = "gateway" });
}
