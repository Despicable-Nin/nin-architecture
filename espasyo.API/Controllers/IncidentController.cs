using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class IncidentController(IncidentService incidentService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateIncidentCommand incident)
    {
        var id = await incidentService.CreateAsync(incident);
        return Created("api/incident", new { Id = id });
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkCreate([FromBody] BulkCreateIncidentsCommand command)
    {
        var result = await incidentService.BulkCreateAsync(command);
        return Ok(new { CreatedCount = result.CreatedCount });
    }

    [HttpGet]
    public async Task<IActionResult> GetPaginated([FromQuery] string search = "", [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await incidentService.GetPaginatedAsync(search, pageNumber, pageSize);
        return Ok(new { Page = pageNumber, PageSize = pageSize, TotalCount = result.TotalCount, Items = result.Items });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var incident = await incidentService.GetByIdAsync(id);
        if (incident == null) return NotFound();
        return Ok(incident);
    }

    [HttpGet("enums")]
    public async Task<IActionResult> GetEnums([FromQuery] string? name)
    {
        var enums = await incidentService.GetEnumsAsync(name);
        return Ok(enums);
    }

    [HttpPut("clusters")]
    public async Task<IActionResult> GenerateClusters()
    {
        var result = await incidentService.GenerateClustersAsync();
        return Ok(result);
    }

    [HttpPut("grouped-clusters")]
    public async Task<IActionResult> GenerateGroupedClusters()
    {
        var result = await incidentService.GenerateGroupedClustersAsync();
        return Ok(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete()
    {
        await incidentService.ClearAsync();
        return NoContent();
    }

    [HttpPost("forecast/statistical")]
    public async Task<IActionResult> GenerateStatisticalForecast([FromBody] StatisticalForecastRequest request)
    {
        var forecast = await incidentService.GenerateStatisticalForecastAsync(request);
        return Ok(forecast);
    }

    [HttpPost("forecast/validate")]
    public async Task<IActionResult> ValidateForecastModel([FromBody] ValidateForecastModelCommand request)
    {
        var validation = await incidentService.ValidateForecastModelAsync(request);
        return Ok(validation);
    }

    [HttpPost("forecast/assess-data-quality")]
    public async Task<IActionResult> AssessDataQuality([FromBody] IEnumerable<ClusterGroup> clusterData)
    {
        var assessment = await incidentService.AssessDataQualityAsync(clusterData);
        return Ok(assessment);
    }

    [HttpPost("forecast/hotspots")]
    public async Task<IActionResult> PredictHotspots([FromBody] PredictHotspotsCommand command)
    {
        var hotspots = await incidentService.PredictHotspotsAsync(command);
        return Ok(hotspots);
    }

    [HttpPost("anomalies")]
    public async Task<IActionResult> DetectAnomalies([FromBody] DetectAnomaliesCommand command)
    {
        var anomalies = await incidentService.DetectAnomaliesAsync(command);
        return Ok(anomalies);
    }
}
