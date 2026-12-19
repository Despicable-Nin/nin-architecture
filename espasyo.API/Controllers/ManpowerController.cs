using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ManpowerController(IManpowerService manpowerService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ManpowerDto[]), 200)]
    public async Task<IActionResult> GetManpower()
    {
        var result = await manpowerService.GetAllAsync();
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), 201)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> CreateManpower([FromBody] CreateManpowerCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var id = await manpowerService.CreateAsync(command);
            return Created($"api/manpower/{id}", new { Id = id });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("upsert")]
    [ProducesResponseType(typeof(ManpowerDto), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> UpsertManpower([FromBody] CreateManpowerCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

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
    [ProducesResponseType(typeof(ManpowerDto), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetManpowerById(Guid id)
    {
        var result = await manpowerService.GetByIdAsync(id);
        if (result == null)
            return NotFound($"Manpower allocation with ID {id} not found");
        return Ok(result);
    }

    [HttpGet("precinct/{precinctId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<ManpowerDto>), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetManpowerByPrecinct(Guid precinctId)
    {
        var result = await manpowerService.GetByPrecinctAsync(precinctId);
        var list = result.ToList();
        if (!list.Any())
            return NotFound($"No manpower allocations found for precinct {precinctId}");
        return Ok(list);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(void), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> UpdateManpower(Guid id, [FromBody] UpdateManpowerCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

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
    }

    [HttpPost("analyze")]
    [ProducesResponseType(typeof(DynamicAllocationResponse), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> AnalyzeManpowerNeeds([FromBody] ManpowerAnalysisRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await manpowerService.AnalyzeManpowerAsync(request);
        return Ok(result);
    }

    [HttpPost("allocate-dynamic")]
    [ProducesResponseType(typeof(DynamicAllocationResponse), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> CalculateDynamicAllocation([FromBody] DynamicAllocationRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await manpowerService.CalculateDynamicAllocationAsync(request);
        return Ok(result);
    }

    [HttpGet("summary/{year}")]
    [ProducesResponseType(typeof(ManpowerSummary), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetManpowerSummary(int year)
    {
        var result = await manpowerService.GetSummaryAsync(year);
        return Ok(result);
    }

    [HttpGet("precincts")]
    [ProducesResponseType(typeof(PrecinctData[]), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetPrecincts()
    {
        var result = await manpowerService.GetPrecinctsAsync();
        return Ok(result);
    }

    [HttpPost("precincts/upsert")]
    [ProducesResponseType(typeof((int TotalProcessed, int Created, int Updated)), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> UpsertPrecincts([FromBody] UpsertPrecinctsRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (total, created, updated) = await manpowerService.UpsertPrecinctsAsync(request);
        return Ok(new { Message = $"Successfully processed {total} precincts", TotalProcessed = total, Created = created, Updated = updated });
    }

    [HttpGet("shifts")]
    [ProducesResponseType(typeof(ShiftInfo[]), 200)]
    public async Task<IActionResult> GetAvailableShifts()
    {
        var result = await manpowerService.GetAvailableShiftsAsync();
        return Ok(result);
    }
}
