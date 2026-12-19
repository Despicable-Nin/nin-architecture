namespace espasyo.API.Entities;

public class SpatialForecastResult
{
    public Guid Id { get; private set; }
    public Guid ForecastRunId { get; private set; }
    public string PrecinctName { get; set; } = string.Empty;
    public uint ClusterId { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public int Month { get; private set; }
    public int Year { get; private set; }
    public double PredictedValue { get; private set; }
    public double LowerBound { get; private set; }
    public double UpperBound { get; private set; }
    public double Confidence { get; private set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string Trend { get; set; } = string.Empty;

    public ForecastRun? ForecastRun { get; set; }

    protected SpatialForecastResult() { }

    public SpatialForecastResult(
        Guid forecastRunId,
        string precinctName,
        uint clusterId,
        double? latitude,
        double? longitude,
        int month,
        int year,
        double predictedValue,
        double lowerBound,
        double upperBound,
        double confidence,
        string riskLevel,
        string trend)
    {
        Id = Guid.NewGuid();
        ForecastRunId = forecastRunId;
        PrecinctName = precinctName ?? string.Empty;
        ClusterId = clusterId;
        Latitude = latitude;
        Longitude = longitude;
        Month = month;
        Year = year;
        PredictedValue = predictedValue;
        LowerBound = lowerBound;
        UpperBound = upperBound;
        Confidence = confidence;
        RiskLevel = riskLevel ?? string.Empty;
        Trend = trend ?? string.Empty;
    }
}
