using espasyo.API.Models;

namespace espasyo.API.Services;

public class ForecastRunService : IForecastRunService
{
    private static readonly List<ForecastRunDto> _runs = new();
    private static readonly Dictionary<Guid, List<object>> _results = new();
    private static readonly Dictionary<Guid, object> _spatialData = new();
    private static readonly Dictionary<Guid, object> _timeOfDayData = new();
    private static readonly Dictionary<Guid, List<object>> _riskPeriods = new();
    private static readonly Dictionary<Guid, object> _historicalData = new();

    public Task<ForecastRunDto> CreateAsync(SaveForecastRunCommand command)
    {
        var run = new ForecastRunDto(Guid.NewGuid(), command.Name, DateTime.UtcNow);
        _runs.Add(run);
        return Task.FromResult(run);
    }

    public Task<(int Total, IEnumerable<ForecastRunDto> Items)> GetAllAsync(int page, int pageSize)
    {
        var total = _runs.Count;
        var items = (IEnumerable<ForecastRunDto>)_runs.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult((total, items));
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        var run = _runs.FirstOrDefault(r => r.Id == id);
        if (run == null) return Task.FromResult(false);
        _runs.Remove(run);
        _results.Remove(id);
        return Task.FromResult(true);
    }

    public Task<List<object>> GetResultsAsync(Guid forecastRunId)
    {
        return Task.FromResult(_results.GetValueOrDefault(forecastRunId, new List<object>()));
    }

    public Task<object> GetSpatialDataAsync(Guid forecastRunId)
    {
        return Task.FromResult((object)new { data = new object[0], message = "Spatial data (placeholder)" });
    }

    public Task<object> GetTimeOfDayDataAsync(Guid forecastRunId)
    {
        if (!_results.ContainsKey(forecastRunId))
            throw new KeyNotFoundException($"Forecast run {forecastRunId} was not found");
        return Task.FromResult((object)new { data = new object[0], message = "Time-of-day data (placeholder)" });
    }

    public Task<List<object>> GetRiskPeriodsAsync(Guid forecastRunId)
    {
        return Task.FromResult(_riskPeriods.GetValueOrDefault(forecastRunId, new List<object>()));
    }

    public Task<object> GetHistoricalDataAsync(Guid forecastRunId)
    {
        if (!_results.ContainsKey(forecastRunId))
            throw new KeyNotFoundException($"No historical data found for forecast run {forecastRunId}");
        return Task.FromResult((object)new { data = new object[0], message = "Historical data (placeholder)" });
    }

    public Task<object> EvaluateAsync(Guid forecastRunId)
    {
        return Task.FromResult<object>(new { accuracy = 0.92, precision = 0.88, recall = 0.85, message = "Evaluation complete (placeholder)" });
    }

    public Task<ForecastRunDto> SaveSnapshotAsync(SaveForecastSnapshotCommand command)
    {
        var run = _runs.FirstOrDefault(r => r.Id == command.ForecastRunId);
        if (run == null)
            throw new ArgumentException($"Forecast run {command.ForecastRunId} not found");
        return Task.FromResult(run);
    }

    public void Clear()
    {
        _runs.Clear();
        _results.Clear();
        _spatialData.Clear();
        _timeOfDayData.Clear();
        _riskPeriods.Clear();
        _historicalData.Clear();
    }
}
