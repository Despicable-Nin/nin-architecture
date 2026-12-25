using espasyo.API.Data;
using espasyo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace espasyo.API.Services;

public class IncidentService(ApplicationDbContext context) : IIncidentService
{
    public async Task<Guid> CreateAsync(CreateIncidentCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
            throw new ArgumentException("Incident title is required");

        var entity = new Entities.Incident(
            caseId: null,
            address: command.Title,
            severity: command.Severity,
            crimeType: command.CrimeType,
            motive: string.Empty,
            weather: string.Empty,
            additionalInformation: command.Description,
            DateTimeOffset.UtcNow);

        context.Incidents.Add(entity);
        await context.SaveChangesAsync();

        return entity.Id;
    }

    public async Task<BulkCreateResult> BulkCreateAsync(BulkCreateIncidentsCommand command)
    {
        if (command.Incidents == null || !command.Incidents.Any())
            throw new ArgumentException("At least one incident is required");

        var entities = command.Incidents!.Select(cmd =>
            new Entities.Incident(
                caseId: null,
                address: cmd.Title,
                severity: cmd.Severity,
                crimeType: cmd.CrimeType,
                motive: string.Empty,
                weather: string.Empty,
                additionalInformation: cmd.Description,
                DateTimeOffset.UtcNow)).ToList();

        context.Incidents.AddRange(entities);
        await context.SaveChangesAsync();

        return new BulkCreateResult(entities.Count);
    }

    public async Task<PaginatedResult<IncidentDto>> GetPaginatedAsync(string search, int pageNumber, int pageSize)
    {
        var query = context.Incidents.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(i =>
                i.Address != null && i.Address.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                i.AdditionalInformation != null && i.AdditionalInformation.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var total = await query.LongCountAsync();
        var items = await query
            .OrderByDescending(i => i.TimeStamp)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = items.Select(MapToDto).ToList();
        return new PaginatedResult<IncidentDto>(dtos, pageNumber, pageSize, (int)total);
    }

    public async Task<IncidentDto?> GetByIdAsync(Guid id)
    {
        var entity = await context.Incidents
            .FirstOrDefaultAsync(i => i.Id == id);

        return entity != null ? MapToDto(entity) : null;
    }

    public Task<object> GetEnumsAsync(string? name)
    {
        var enums = new
        {
            CrimeTypes = new[] { "Theft", "Assault", "Vandalism", "Burglary", "Fraud" },
            Severities = new[] { "Low", "Medium", "High", "Critical" }
        };
        return Task.FromResult<object>(enums);
    }

    public Task<object> GenerateClustersAsync()
    {
        return Task.FromResult<object>(new { clusters = new object[0], message = "Clusters generated (placeholder)" });
    }

    public Task<object> GenerateGroupedClustersAsync()
    {
        return Task.FromResult<object>(new { groupedClusters = new object[0], message = "Grouped clusters generated (placeholder)" });
    }

    public async Task ClearAsync()
    {
        context.Incidents.RemoveRange(context.Incidents);
        await context.SaveChangesAsync();
    }

    public Task<object> GenerateStatisticalForecastAsync(StatisticalForecastRequest request)
    {
        return Task.FromResult<object>(new { forecast = new object[0], message = "Forecast generated (placeholder)" });
    }

    public Task<object> ValidateForecastModelAsync(ValidateForecastModelCommand request)
    {
        return Task.FromResult<object>(new { validation = new { accuracy = 0.95, confidence = request.ConfidenceLevel }, message = "Validation passed (placeholder)" });
    }

    public Task<object> AssessDataQualityAsync(IEnumerable<ClusterGroup> clusterData)
    {
        return Task.FromResult<object>(new { completeness = 100, consistency = 100, qualityScore = 95, message = "Data quality assessed (placeholder)" });
    }

    public Task<object> PredictHotspotsAsync(PredictHotspotsCommand command)
    {
        return Task.FromResult<object>(new { hotspots = new object[0], message = "Hotspots predicted (placeholder)" });
    }

    public Task<object> DetectAnomaliesAsync(DetectAnomaliesCommand command)
    {
        return Task.FromResult<object>(new { anomalies = new object[0], message = "Anomalies detected (placeholder)" });
    }

    private static IncidentDto MapToDto(Entities.Incident entity) =>
        new(
            entity.Id,
            entity.Address,
            entity.AdditionalInformation,
            entity.CrimeType,
            entity.Severity,
            entity.TimeStamp.DateTime,
            null, // Latitude — not stored in local entity
            null  // Longitude — not stored in local entity
        );
}
