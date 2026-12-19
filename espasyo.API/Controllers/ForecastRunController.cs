using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ForecastRunController(IForecastRunService forecastRunService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(Guid), 201)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> SaveForecastRun([FromBody] SaveForecastRunCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var run = await forecastRunService.CreateAsync(command);
            return Created($"api/forecastrun/{run.Id}", new { Id = run.Id });
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to save forecast run: {ex.Message}");
        }
    }

    [HttpPost("snapshot")]
    [ProducesResponseType(typeof(ForecastRunDto), 201)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> SaveSnapshot([FromBody] SaveForecastSnapshotCommand command, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await forecastRunService.SaveSnapshotAsync(command);
            return Created($"api/forecastrun/{result.Id}", result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to save forecast snapshot: {ex.Message}");
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof((int Total, IEnumerable<ForecastRunDto> Items)), 200)]
    public async Task<IActionResult> GetForecastRuns([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (total, runs) = await forecastRunService.GetAllAsync(page, pageSize);
        return Ok(new { Page = page, PageSize = pageSize, TotalCount = total, Items = runs });
    }

    [HttpGet("{id:guid}/results")]
    [ProducesResponseType(typeof(IEnumerable<object>), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetForecastResults(Guid id)
    {
        var results = await forecastRunService.GetResultsAsync(id);
        if (!results.Any()) return NotFound($"No results found for forecast run {id}");
        return Ok(results);
    }

    [HttpGet("{id:guid}/spatial-data")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> GetSpatialData(Guid id, CancellationToken cancellationToken = default)
    {
        var spatialData = await forecastRunService.GetSpatialDataAsync(id);
        return Ok(spatialData);
    }

    [HttpGet("{id:guid}/time-of-day-data")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetTimeOfDayData(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var timeOfDayData = await forecastRunService.GetTimeOfDayDataAsync(id);
            return Ok(timeOfDayData);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Forecast run {id} was not found");
        }
    }

    [HttpGet("{id:guid}/monthly-risk-periods")]
    [ProducesResponseType(typeof(IEnumerable<object>), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetMonthlyRiskPeriods(Guid id, CancellationToken cancellationToken = default)
    {
        var periods = await forecastRunService.GetRiskPeriodsAsync(id);
        if (periods.Count == 0) return NotFound($"No results found for forecast run {id}");
        return Ok(periods);
    }

    [HttpGet("{id:guid}/historical-data")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetHistoricalData(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var historicalData = await forecastRunService.GetHistoricalDataAsync(id);
            return Ok(historicalData);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"No historical data found for forecast run {id}");
        }
    }

    [HttpGet("{id:guid}/evaluate")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> EvaluateForecastRun(Guid id)
    {
        try
        {
            var result = await forecastRunService.EvaluateAsync(id);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(void), 204)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> DeleteForecastRun(Guid id)
    {
        try
        {
            var deleted = await forecastRunService.DeleteAsync(id);
            if (!deleted) return NotFound($"Forecast run {id} not found");
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"Failed to delete forecast run: {ex.Message}");
        }
    }
}
