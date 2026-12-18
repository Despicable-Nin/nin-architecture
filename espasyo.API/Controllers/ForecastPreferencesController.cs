using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/forecast/preferences")]
[ApiController]
public class ForecastPreferencesController(IForecastPreferencesService forecastPreferencesService) : ControllerBase
{
    [HttpGet("{userId}")]
    [ProducesResponseType(typeof(ForecastPreferencesDto), 200)]
    public async Task<IActionResult> GetPreferences(string userId)
    {
        var prefs = await forecastPreferencesService.GetAsync(userId);
        return Ok(prefs);
    }

    [HttpPut("{userId}")]
    [ProducesResponseType(typeof(ForecastPreferencesDto), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> UpdatePreferences(string userId, [FromBody] UpdatePreferencesRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var prefs = await forecastPreferencesService.UpdateAsync(userId, request);
        return Ok(prefs);
    }
}
