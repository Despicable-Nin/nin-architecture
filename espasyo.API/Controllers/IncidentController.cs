using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace espasyo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class IncidentController(IIncidentService incidentService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(Guid), 201)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> Post([FromBody] CreateIncidentCommand incident)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var id = await incidentService.CreateAsync(incident);
            return Created("api/incident", new { Id = id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("bulk")]
    [ProducesResponseType(typeof(BulkCreateResult), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> BulkCreate([FromBody] BulkCreateIncidentsCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await incidentService.BulkCreateAsync(command);
            return Ok(new { CreatedCount = result.CreatedCount });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof((int Page, int PageSize, int TotalCount, IEnumerable<IncidentDto> Items)), 200)]
    public async Task<IActionResult> GetPaginated([FromQuery] string search = "", [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await incidentService.GetPaginatedAsync(search, pageNumber, pageSize);
        return Ok(new { Page = pageNumber, PageSize = pageSize, TotalCount = result.TotalCount, Items = result.Items });
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(IncidentDto), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var incident = await incidentService.GetByIdAsync(id);
        if (incident == null) return NotFound();
        return Ok(incident);
    }

    [HttpGet("enums")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> GetEnums([FromQuery] string? name)
    {
        var enums = await incidentService.GetEnumsAsync(name);
        return Ok(enums);
    }

    [HttpPut("clusters")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> GenerateClusters()
    {
        var result = await incidentService.GenerateClustersAsync();
        return Ok(result);
    }

    [HttpPut("grouped-clusters")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> GenerateGroupedClusters()
    {
        var result = await incidentService.GenerateGroupedClustersAsync();
        return Ok(result);
    }

    [HttpDelete]
    [ProducesResponseType(typeof(void), 204)]
    public async Task<IActionResult> Delete()
    {
        await incidentService.ClearAsync();
        return NoContent();
    }

    [HttpPost("forecast/statistical")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> GenerateStatisticalForecast([FromBody] StatisticalForecastRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var forecast = await incidentService.GenerateStatisticalForecastAsync(request);
        return Ok(forecast);
    }

    [HttpPost("forecast/validate")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> ValidateForecastModel([FromBody] ValidateForecastModelCommand request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var validation = await incidentService.ValidateForecastModelAsync(request);
        return Ok(validation);
    }

    [HttpPost("forecast/assess-data-quality")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> AssessDataQuality([FromBody] IEnumerable<ClusterGroup> clusterData)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var assessment = await incidentService.AssessDataQualityAsync(clusterData);
        return Ok(assessment);
    }

    [HttpPost("forecast/hotspots")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> PredictHotspots([FromBody] PredictHotspotsCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var hotspots = await incidentService.PredictHotspotsAsync(command);
        return Ok(hotspots);
    }

    [HttpPost("anomalies")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(BadRequestResult), 400)]
    public async Task<IActionResult> DetectAnomalies([FromBody] DetectAnomaliesCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var anomalies = await incidentService.DetectAnomaliesAsync(command);
        return Ok(anomalies);
    }
}
