using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StreetController(StreetService streetService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var result = await streetService.GetAllAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve streets: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateStreetCommand command)
    {
        try
        {
            var result = await streetService.CreateAsync(command);
            return Created("/api/street", result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to create street: {ex.Message}");
        }
    }
}
