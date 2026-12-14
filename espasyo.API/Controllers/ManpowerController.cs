using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ManpowerController(ManpowerService manpowerService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetManpower()
    {
        try
        {
            var result = await manpowerService.GetAllAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve manpower data: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateManpower([FromBody] CreateManpowerCommand command)
    {
        try
        {
            var id = await manpowerService.CreateAsync(command);
            return Created($"api/manpower/{id}", new { Id = id });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to create manpower allocation: {ex.Message}");
        }
    }

    [HttpPost("upsert")]
    public async Task<IActionResult> UpsertManpower([FromBody] CreateManpowerCommand command)
    {
        try
        {
            var result = await manpowerService.UpsertAsync(command);
            return Ok(new { Id = result.Id, Message = "Manpower allocation created or updated successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to upsert manpower allocation: {ex.Message}");
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetManpowerById(Guid id)
    {
        try
        {
            var result = await manpowerService.GetByIdAsync(id);
            if (result == null)
                return NotFound($"Manpower allocation with ID {id} not found");
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve manpower allocation: {ex.Message}");
        }
    }

    [HttpGet("precinct/{precinctId:guid}")]
    public async Task<IActionResult> GetManpowerByPrecinct(Guid precinctId)
    {
        try
        {
            var result = await manpowerService.GetByPrecinctAsync(precinctId);
            var list = result.ToList();
            if (!list.Any())
                return NotFound($"No manpower allocations found for precinct {precinctId}");
            return Ok(list);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve manpower for precinct: {ex.Message}");
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateManpower(Guid id, [FromBody] UpdateManpowerCommand command)
    {
        try
        {
            var success = await manpowerService.UpdateAsync(id, command);
            if (!success)
                return NotFound($"Manpower allocation with ID {id} not found");
            return Ok(new { Id = id, Message = "Manpower allocation updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to update manpower allocation: {ex.Message}");
        }
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> AnalyzeManpowerNeeds([FromBody] ManpowerAnalysisRequest request)
    {
        try
        {
            var result = await manpowerService.AnalyzeManpowerAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to analyze manpower needs: {ex.Message}");
        }
    }

    [HttpPost("allocate-dynamic")]
    public async Task<IActionResult> CalculateDynamicAllocation([FromBody] DynamicAllocationRequest request)
    {
        try
        {
            var result = await manpowerService.CalculateDynamicAllocationAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to calculate dynamic allocation: {ex.Message}");
        }
    }

    [HttpGet("summary/{year}")]
    public async Task<IActionResult> GetManpowerSummary(int year)
    {
        try
        {
            var result = await manpowerService.GetSummaryAsync(year);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve manpower summary: {ex.Message}");
        }
    }

    [HttpGet("precincts")]
    public async Task<IActionResult> GetPrecincts()
    {
        try
        {
            var result = await manpowerService.GetPrecinctsAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve precincts: {ex.Message}");
        }
    }

    [HttpPost("precincts/upsert")]
    public async Task<IActionResult> UpsertPrecincts([FromBody] UpsertPrecinctsRequest request)
    {
        try
        {
            var (total, created, updated) = await manpowerService.UpsertPrecinctsAsync(request);
            return Ok(new { Message = $"Successfully processed {total} precincts", TotalProcessed = total, Created = created, Updated = updated });
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to upsert precincts: {ex.Message}");
        }
    }

    [HttpGet("shifts")]
    public async Task<IActionResult> GetAvailableShifts()
    {
        try
        {
            var result = await manpowerService.GetAvailableShiftsAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to retrieve shifts: {ex.Message}");
        }
    }
}
