using espasyo.API.Models;

namespace espasyo.API.Services;

public interface IIncidentService
{
    Task<Guid> CreateAsync(CreateIncidentCommand command);
    Task<BulkCreateResult> BulkCreateAsync(BulkCreateIncidentsCommand command);
    Task<PaginatedResult<IncidentDto>> GetPaginatedAsync(string search, int pageNumber, int pageSize);
    Task<IncidentDto?> GetByIdAsync(Guid id);
    Task<object> GetEnumsAsync(string? name);
    Task<object> GenerateClustersAsync();
    Task<object> GenerateGroupedClustersAsync();
    Task ClearAsync();
    Task<object> GenerateStatisticalForecastAsync(StatisticalForecastRequest request);
    Task<object> ValidateForecastModelAsync(ValidateForecastModelCommand request);
    Task<object> AssessDataQualityAsync(IEnumerable<ClusterGroup> clusterData);
    Task<object> PredictHotspotsAsync(PredictHotspotsCommand command);
    Task<object> DetectAnomaliesAsync(DetectAnomaliesCommand command);
}
