namespace espasyo.API.Entities;

public class ForecastResult
{
    public Guid Id { get; private set; }
    public Guid ForecastRunId { get; private set; }
    public string PrecinctName { get; set; } = string.Empty;
    public string CrimeType { get; set; } = string.Empty;
    public uint ClusterId { get; private set; }
    public int Month { get; private set; }
    public int Year { get; private set; }
    public double PredictedValue { get; private set; }
    public double LowerBound { get; private set; }
    public double UpperBound { get; private set; }
    public double Confidence { get; private set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string Trend { get; set; } = string.Empty;
    public string? Shift { get; set; }

    public ForecastRun? ForecastRun { get; set; }

    protected ForecastResult() { }

    public ForecastResult(
        Guid forecastRunId,
        string precinctName,
        string crimeType,
        uint clusterId,
        int month,
        int year,
        double predictedValue,
        double lowerBound,
        double upperBound,
        double confidence,
        string riskLevel,
        string trend,
        string? shift = null)
    {
        Id = Guid.NewGuid();
        ForecastRunId = forecastRunId;
        PrecinctName = precinctName ?? string.Empty;
        CrimeType = crimeType ?? string.Empty;
        ClusterId = clusterId;
        Month = month;
        Year = year;
        PredictedValue = predictedValue;
        LowerBound = lowerBound;
        UpperBound = upperBound;
        Confidence = confidence;
        RiskLevel = riskLevel ?? string.Empty;
        Trend = trend ?? string.Empty;
        Shift = shift;
    }
}
