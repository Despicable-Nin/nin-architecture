namespace espasyo.API.Entities;

public class SeasonalDecompositionResult
{
    public Guid Id { get; private set; }
    public Guid ForecastRunId { get; private set; }
    public string PrecinctName { get; set; } = string.Empty;
    public string CrimeType { get; set; } = string.Empty;
    public string TrendData { get; set; } = string.Empty;
    public string SeasonalData { get; set; } = string.Empty;
    public string ResidualData { get; set; } = string.Empty;
    public double StrengthTrend { get; private set; }
    public double StrengthSeasonal { get; private set; }
    public int PeakMonth { get; private set; }
    public int TroughMonth { get; private set; }

    public ForecastRun? ForecastRun { get; set; }

    protected SeasonalDecompositionResult() { }

    public SeasonalDecompositionResult(
        Guid forecastRunId,
        string precinctName,
        string crimeType,
        string trendData,
        string seasonalData,
        string residualData,
        double strengthTrend,
        double strengthSeasonal,
        int peakMonth,
        int troughMonth)
    {
        Id = Guid.NewGuid();
        ForecastRunId = forecastRunId;
        PrecinctName = precinctName ?? string.Empty;
        CrimeType = crimeType ?? string.Empty;
        TrendData = trendData ?? string.Empty;
        SeasonalData = seasonalData ?? string.Empty;
        ResidualData = residualData ?? string.Empty;
        StrengthTrend = strengthTrend;
        StrengthSeasonal = strengthSeasonal;
        PeakMonth = peakMonth;
        TroughMonth = troughMonth;
    }
}
