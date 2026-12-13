using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/forecast/preferences")]
[ApiController]
public class ForecastPreferencesController : ControllerBase
{
    [HttpGet("{userId}")]
    public IActionResult GetPreferences(string userId) => Ok();

    [HttpPut("{userId}")]
    public IActionResult UpdatePreferences(string userId) => Ok();
}
