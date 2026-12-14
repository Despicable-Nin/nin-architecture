namespace espasyo.API.Models;

public record ManpowerDto(
    Guid Id,
    Guid PrecinctId,
    string PrecinctName,
    int HeadCount,
    int Shift,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public record CreateManpowerCommand(
    Guid PrecinctId,
    string PrecinctName,
    int HeadCount,
    int Shift,
    string Status = "Active");

public record UpdateManpowerCommand(
    Guid Id,
    Guid? PrecinctId = null,
    string? PrecinctName = null,
    int? HeadCount = null,
    int? Shift = null,
    string? Status = null);

public record ManpowerAnalysisRequest(
    int Year,
    Dictionary<Guid, int> PredictedCaseCounts = null!);

public record DynamicAllocationRequest(
    List<ForecastData> Forecasts);

public record ForecastData(
    Guid PrecinctId,
    int PredictedCount);

public record AllocationRecommendation(
    string PrecinctId,
    int PredictedCrimes,
    int RecommendedManpower,
    string WorkloadLevel,
    string Justification);

public record DynamicAllocationResponse(
    List<AllocationRecommendation> Recommendations);

public record UpsertPrecinctsRequest(
    List<PrecinctData> Precincts);

public record PrecinctData(
    string Name,
    string Code,
    int? Population,
    decimal? AreaKm2,
    decimal? Latitude,
    decimal? Longitude,
    string? Description,
    string? ContactInfo);

public record ManpowerSummary(
    int Year,
    int TotalPrecincts,
    int TotalManpower,
    double AverageAllocation,
    List<PrecinctBreakdown> PrecinctBreakdown);

public record PrecinctBreakdown(
    string Precinct,
    int Allocation);

public record ShiftInfo(
    int Value,
    string Name,
    string DisplayName);
