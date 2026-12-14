using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PrecinctsController(PrecinctsService precinctsService) : ControllerBase
{
    [HttpGet("streets")]
    public async Task<IActionResult> GetAllPrecinctStreets()
    {
        try
        {
            var result = await precinctsService.GetAllPrecinctStreetsAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve precinct streets: {ex.Message}");
        }
    }

    [HttpGet("{code}/streets")]
    public async Task<IActionResult> GetPrecinctStreets(string code)
    {
        try
        {
            var result = await precinctsService.GetPrecinctStreetsAsync(code);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve streets for precinct '{code}': {ex.Message}");
        }
    }
}
