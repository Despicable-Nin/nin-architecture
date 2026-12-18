namespace espasyo.API.Entities;

public class AnalysisRun
{
    public Guid Id { get; private set; }
    public string ParametersJson { get; set; } = string.Empty;
    public string ClusterGroupsJson { get; set; } = string.Empty;
    public string QualityMetricsJson { get; set; } = string.Empty;
    public string CreatedById { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    protected AnalysisRun() { }

    public AnalysisRun(string parametersJson, string clusterGroupsJson,
        string qualityMetricsJson, string createdById)
    {
        Id = Guid.NewGuid();
        ParametersJson = parametersJson ?? string.Empty;
        ClusterGroupsJson = clusterGroupsJson ?? string.Empty;
        QualityMetricsJson = qualityMetricsJson ?? string.Empty;
        CreatedById = createdById ?? string.Empty;
        CreatedAt = DateTimeOffset.UtcNow;
    }
}
