using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AnalysisRunController(AnalysisRunService analysisRunService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAnalysisRunRequest request)
    {
        try
        {
            var userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system"
                : "system";

            var run = await analysisRunService.CreateAsync(request, userId);
            return CreatedAtAction(nameof(GetById), new { id = run.Id }, run);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet]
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
