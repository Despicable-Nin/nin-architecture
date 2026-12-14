namespace espasyo.API.Models;

public record IncidentDto(
    Guid Id,
    string? Title,
    string? Description,
    string? CrimeType,
    string? Severity,
    DateTime ReportedAt,
    double? Latitude,
    double? Longitude);

public record CreateIncidentCommand(
    string Title,
    string? Description,
    string CrimeType,
    string Severity,
    double Latitude,
    double Longitude);

public record BulkCreateIncidentsCommand(IEnumerable<CreateIncidentCommand> Incidents);

public record GetPaginatedListQuery(string Search, int PageNumber, int PageSize);

public record GetIncidentByIdQuery(Guid Id);

public record GetEnumsQuery { public string? Name { get; init; } }

public record GetClustersQuery;
public record GetGroupedClustersQuery;
public record ClearIncidentCommand;

public record StatisticalForecastRequest(
    IEnumerable<ClusterGroup>? ClusterData,
    int Horizon,
    double ConfidenceLevel,
    string ModelType,
    bool IncludeSeasonality,
    bool WeightRecentData,
    bool IncludeTimeOfDay,
    bool IncludeMonthOfYear,
    bool IncludeTrend,
    string? CrimeTypeFilter,
    string? SeverityFilter,
    object? CustomThresholds,
    object? RiskScoringConfig);

public record ClusterGroup(string ClusterId, IEnumerable<ClusterPoint> Points);
public record ClusterPoint(double X, double Y);

public record PredictHotspotsCommand(
    IEnumerable<ClusterGroup> ClusterData,
    int Horizon);

public record DetectAnomaliesCommand(
    IEnumerable<ClusterGroup> ClusterData,
    double Threshold);

public record ValidateForecastModelCommand(
    IEnumerable<ClusterGroup>? ClusterData,
    int Horizon,
    double ConfidenceLevel,
    string ModelType,
    bool IncludeSeasonality,
    bool WeightRecentData,
    bool IncludeTimeOfDay,
    bool IncludeMonthOfYear,
    bool IncludeTrend,
    string? CrimeTypeFilter,
    string? SeverityFilter);

public record BulkCreateResult(int CreatedCount);
public record PaginatedResult<T>(IEnumerable<T> Items, int PageNumber, int PageSize, int TotalCount);
