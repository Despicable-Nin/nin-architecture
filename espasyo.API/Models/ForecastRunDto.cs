namespace espasyo.API.Models;

public record ForecastRunDto(
    Guid Id,
    string Name,
    DateTime CreatedAt,
    Guid PrecinctId,
    int Horizon,
    double ConfidenceLevel,
    string ModelType,
    string Status,
    string GeneratedById,
    int TotalSeries);

public record SaveForecastRunCommand(string Name, string ParametersJson);
public record SaveForecastSnapshotCommand(Guid ForecastRunId, string SnapshotData);
public record GetForecastRunsQuery { public int Page { get; init; } = 1; public int PageSize { get; init; } = 20; }
public record GetForecastResultsQuery(Guid ForecastRunId);
public record GetForecastSpatialDataQuery(Guid ForecastRunId);
public record GetForecastTimeOfDayDataQuery(Guid ForecastRunId);
public record GetForecastRiskPeriodsQuery(Guid ForecastRunId);
public record GetForecastHistoricalDataQuery(Guid ForecastRunId);
public record EvaluateForecastRunQuery(Guid ForecastRunId);
