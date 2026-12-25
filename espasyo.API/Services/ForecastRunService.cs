using espasyo.API.Data;
using espasyo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace espasyo.API.Services;

public class ForecastRunService(ApplicationDbContext context) : IForecastRunService
{
    public async Task<ForecastRunDto> CreateAsync(SaveForecastRunCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Forecast run name is required");

        var entity = new Entities.ForecastRun(
            precinctId: Guid.Empty,
            precinctName: "Unknown",
            horizon: 6,
            confidenceLevel: 0.95,
            modelType: "Linear",
            generatedById: "system",
            name: command.Name);

        context.ForecastRuns.Add(entity);
        await context.SaveChangesAsync();

        return MapToDto(entity);
    }

    public async Task<(int Total, IEnumerable<ForecastRunDto> Items)> GetAllAsync(int page, int pageSize)
    {
        var total = (int)await context.ForecastRuns.LongCountAsync();

        var entities = await context.ForecastRuns
            .OrderByDescending(f => f.RunAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = entities.Select(MapToDto).ToList();
        return (total, items);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await context.ForecastRuns.FindAsync(id);
        if (entity == null) return false;

        context.ForecastRuns.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<object>> GetResultsAsync(Guid forecastRunId)
    {
        var results = await context.ForecastResults
            .Where(f => f.ForecastRunId == forecastRunId)
            .ToListAsync();

        if (!results.Any()) return new List<object>();

        return results.Select(r => (object)new
        {
            r.Id,
            r.CrimeType,
            r.Month,
            r.Year,
            r.PredictedValue,
            r.LowerBound,
            r.UpperBound,
            r.Confidence,
            r.RiskLevel,
            r.Trend,
            r.Shift
        }).ToList();
    }

    public async Task<object> GetSpatialDataAsync(Guid forecastRunId)
    {
        var results = await context.SpatialForecastResults
            .Where(f => f.ForecastRunId == forecastRunId)
            .ToListAsync();

        return new { data = results.Select(r => new
        {
            r.Id,
            r.PrecinctName,
            r.ClusterId,
            r.Latitude,
            r.Longitude,
            r.Month,
            r.Year,
            r.PredictedValue,
            r.LowerBound,
            r.UpperBound,
            r.Confidence,
            r.RiskLevel,
            r.Trend
        }).ToList(), message = "Spatial data retrieved" };
    }

    public async Task<object> GetTimeOfDayDataAsync(Guid forecastRunId)
    {
        var exists = await context.ForecastRuns.AnyAsync(f => f.Id == forecastRunId);
        if (!exists)
            throw new KeyNotFoundException($"Forecast run {forecastRunId} was not found");

        return new { data = new object[0], message = "Time-of-day data (placeholder)" };
    }

    public async Task<List<object>> GetRiskPeriodsAsync(Guid forecastRunId)
    {
        var results = await context.SeasonalDecompositionResults
            .Where(f => f.ForecastRunId == forecastRunId)
            .ToListAsync();

        return results.Select(r => (object)new
        {
            r.Id,
            r.PrecinctName,
            r.CrimeType,
            r.TrendData,
            r.SeasonalData,
            r.ResidualData,
            r.StrengthTrend,
            r.StrengthSeasonal,
            r.PeakMonth,
            r.TroughMonth
        }).ToList();
    }

    public async Task<object> GetHistoricalDataAsync(Guid forecastRunId)
    {
        var exists = await context.ForecastRuns.AnyAsync(f => f.Id == forecastRunId);
        if (!exists)
            throw new KeyNotFoundException($"No historical data found for forecast run {forecastRunId}");

        return new { data = new object[0], message = "Historical data (placeholder)" };
    }

    public async Task<object> EvaluateAsync(Guid forecastRunId)
    {
        var exists = await context.ForecastRuns.AnyAsync(f => f.Id == forecastRunId);
        if (!exists)
            throw new ArgumentException($"Forecast run {forecastRunId} not found");

        return new { accuracy = 0.92, precision = 0.88, recall = 0.85, message = "Evaluation complete (placeholder)" };
    }

    public async Task<ForecastRunDto> SaveSnapshotAsync(SaveForecastSnapshotCommand command)
    {
        var entity = await context.ForecastRuns.FindAsync(command.ForecastRunId);
        if (entity == null)
            throw new ArgumentException($"Forecast run {command.ForecastRunId} not found");

        return MapToDto(entity);
    }

    public void Clear()
    {
        context.ForecastResults.RemoveRange(context.ForecastResults);
        context.SpatialForecastResults.RemoveRange(context.SpatialForecastResults);
        context.SeasonalDecompositionResults.RemoveRange(context.SeasonalDecompositionResults);
        context.ForecastRuns.RemoveRange(context.ForecastRuns);
    }

    private static ForecastRunDto MapToDto(Entities.ForecastRun entity) =>
        new(
            entity.Id,
            entity.Name,
            entity.RunAt.DateTime,
            entity.PrecinctId,
            entity.Horizon,
            entity.ConfidenceLevel,
            entity.ModelType,
            entity.Status,
            entity.GeneratedById,
            entity.TotalSeries);
}
