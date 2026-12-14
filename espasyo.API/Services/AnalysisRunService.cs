using espasyo.API.Models;

namespace espasyo.API.Services;

public class AnalysisRunService : IAnalysisRunService
{
    private static readonly List<AnalysisRunDto> _runs = new();

    public Task<AnalysisRunDto> CreateAsync(CreateAnalysisRunRequest request, string userId = "system")
    {
        var run = new AnalysisRunDto(
            Guid.NewGuid(),
            request.ParametersJson,
            request.ClusterGroupsJson,
            request.QualityMetricsJson,
            userId,
            DateTime.UtcNow);
        _runs.Add(run);
        return Task.FromResult(run);
    }

    public Task<(int Total, IEnumerable<AnalysisRunDto> Items)> GetAllAsync(int page = 1, int pageSize = 20)
    {
        var total = _runs.Count;
        var items = (IEnumerable<AnalysisRunDto>)_runs.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult((total, items));
    }

    public Task<AnalysisRunDto?> GetByIdAsync(Guid id)
    {
        var run = _runs.FirstOrDefault(r => r.Id == id);
        return Task.FromResult(run);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        var run = _runs.FirstOrDefault(r => r.Id == id);
        if (run == null) return Task.FromResult(false);
        _runs.Remove(run);
        return Task.FromResult(true);
    }

    public void Clear()
    {
        _runs.Clear();
    }
}
