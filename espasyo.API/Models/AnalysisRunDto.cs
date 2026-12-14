namespace espasyo.API.Models;

public record AnalysisRunDto(
    Guid Id,
    string ParametersJson,
    string ClusterGroupsJson,
    string QualityMetricsJson,
    string CreatedBy,
    DateTime CreatedAt);

public record CreateAnalysisRunRequest(
    string ParametersJson,
    string ClusterGroupsJson,
    string QualityMetricsJson);
