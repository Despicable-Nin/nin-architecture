using espasyo.API.Models;

namespace espasyo.API.Services;

public interface IForecastRunService
{
    Task<ForecastRunDto> CreateAsync(SaveForecastRunCommand command);
    Task<(int Total, IEnumerable<ForecastRunDto> Items)> GetAllAsync(int page, int pageSize);
    Task<bool> DeleteAsync(Guid id);
    Task<List<object>> GetResultsAsync(Guid forecastRunId);
    Task<object> GetSpatialDataAsync(Guid forecastRunId);
    Task<object> GetTimeOfDayDataAsync(Guid forecastRunId);
    Task<List<object>> GetRiskPeriodsAsync(Guid forecastRunId);
    Task<object> GetHistoricalDataAsync(Guid forecastRunId);
    Task<object> EvaluateAsync(Guid forecastRunId);
    Task<ForecastRunDto> SaveSnapshotAsync(SaveForecastSnapshotCommand command);
}
