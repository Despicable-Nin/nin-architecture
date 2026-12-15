using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StreetController(IStreetService streetService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesErrorResponseType(typeof(BadRequestResult))]
    public async Task<ActionResult<GetStreetsResponse>> Get()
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
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesErrorResponseType(typeof(BadRequestResult))]
    public async Task<ActionResult<StreetResult>> Post([FromBody] CreateStreetCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await streetService.CreateAsync(command);
            return Created("/api/street", result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to create street: {ex.Message}");
        }
    }
}
