using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ForecastRunController : ControllerBase
{
    [HttpPost]
    public IActionResult SaveForecastRun() => Ok();

    [HttpPost("snapshot")]
    public IActionResult SaveSnapshot() => Ok();

    [HttpGet]
    public IActionResult GetForecastRuns() => Ok();

    [HttpGet("{id:guid}/results")]
    public IActionResult GetForecastResults(Guid id) => Ok();

    [HttpGet("{id:guid}/spatial-data")]
    public IActionResult GetSpatialData(Guid id) => Ok();

    [HttpGet("{id:guid}/time-of-day-data")]
    public IActionResult GetTimeOfDayData(Guid id) => Ok();

    [HttpGet("{id:guid}/monthly-risk-periods")]
    public IActionResult GetMonthlyRiskPeriods(Guid id) => Ok();

    [HttpGet("{id:guid}/historical-data")]
    public IActionResult GetHistoricalData(Guid id) => Ok();

    [HttpGet("{id:guid}/evaluate")]
    public IActionResult EvaluateForecastRun(Guid id) => Ok();

    [HttpDelete("{id:guid}")]
    public IActionResult DeleteForecastRun(Guid id) => Ok();
}
