using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/forecast/preferences")]
[ApiController]
public class ForecastPreferencesController(ForecastPreferencesService forecastPreferencesService) : ControllerBase
{
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetPreferences(string userId)
    {
        var prefs = await forecastPreferencesService.GetAsync(userId);
        return Ok(prefs);
    }

    [HttpPut("{userId}")]
    public async Task<IActionResult> UpdatePreferences(string userId, [FromBody] UpdatePreferencesRequest request)
    {
        var prefs = await forecastPreferencesService.UpdateAsync(userId, request);
        return Ok(prefs);
    }
}
