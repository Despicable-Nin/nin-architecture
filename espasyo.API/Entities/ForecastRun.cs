namespace espasyo.API.Entities;

public class ForecastRun
{
    public Guid Id { get; private set; }
    public Guid PrecinctId { get; private set; }
    public string PrecinctName { get; set; } = string.Empty;
    public DateTimeOffset RunAt { get; private set; }
    public int Horizon { get; private set; }
    public double ConfidenceLevel { get; private set; }
    public string ModelType { get; set; } = string.Empty;
    public string RequestedModelType { get; set; } = string.Empty;
    public string EffectiveModelType { get; set; } = string.Empty;
    public string? ModelFallbackReason { get; set; }
    public string HistoricalDataJson { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TotalSeries { get; private set; }
    public string GeneratedById { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public ICollection<ForecastResult> ForecastResults { get; private set; } = new List<ForecastResult>();
    public ICollection<SpatialForecastResult> SpatialResults { get; private set; } = new List<SpatialForecastResult>();
    public ICollection<SeasonalDecompositionResult> SeasonalResults { get; private set; } = new List<SeasonalDecompositionResult>();

    protected ForecastRun() { }

    public ForecastRun(
        Guid precinctId,
        string precinctName,
        int horizon,
        double confidenceLevel,
        string modelType,
        string generatedById,
        string name = "",
        string status = "Draft",
        string? historicalDataJson = null,
        string? requestedModelType = null,
        string? effectiveModelType = null,
        string? modelFallbackReason = null)
    {
        Id = Guid.NewGuid();
        PrecinctId = precinctId;
        PrecinctName = precinctName ?? string.Empty;
        RunAt = DateTimeOffset.UtcNow;
        Horizon = horizon;
        ConfidenceLevel = confidenceLevel;
        ModelType = modelType ?? string.Empty;
        Status = status ?? "Draft";
        GeneratedById = generatedById ?? string.Empty;
        Name = name ?? string.Empty;
        HistoricalDataJson = historicalDataJson ?? string.Empty;
        RequestedModelType = requestedModelType ?? modelType ?? string.Empty;
        EffectiveModelType = effectiveModelType ?? modelType ?? string.Empty;
        ModelFallbackReason = modelFallbackReason;
    }

    public void MarkCompleted(int totalSeries)
    {
        Status = "Completed";
        TotalSeries = totalSeries;
    }

    public void MarkFailed()
    {
        Status = "Failed";
    }

    public void Archive()
    {
        Status = "Archived";
    }
}
