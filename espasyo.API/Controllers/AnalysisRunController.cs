using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AnalysisRunController(IAnalysisRunService analysisRunService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(AnalysisRunDto), 201)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> Create([FromBody] CreateAnalysisRunRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system"
                : "system";

            var run = await analysisRunService.CreateAsync(request, userId);
            return CreatedAtAction(nameof(GetById), new { id = run.Id }, run);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof((int Total, IEnumerable<AnalysisRunDto> Items)), 200)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var (total, runs) = await analysisRunService.GetAllAsync(page, pageSize);
            return Ok(new { Page = page, PageSize = pageSize, TotalCount = total, Items = runs });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AnalysisRunDto), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var run = await analysisRunService.GetByIdAsync(id);
            if (run == null) return NotFound($"Analysis run {id} not found");
            return Ok(run);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(void), 204)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var deleted = await analysisRunService.DeleteAsync(id);
            if (!deleted) return NotFound($"Analysis run {id} not found");
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}
