using espasyo.API.Data;
using espasyo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace espasyo.API.Services;

public class AnalysisRunService(ApplicationDbContext context) : IAnalysisRunService
{
    public async Task<AnalysisRunDto> CreateAsync(CreateAnalysisRunRequest request, string userId = "system")
    {
        if (string.IsNullOrWhiteSpace(request.ParametersJson))
            throw new ArgumentException("ParametersJson is required");

        var entity = new Entities.AnalysisRun(
            request.ParametersJson,
            request.ClusterGroupsJson ?? string.Empty,
            request.QualityMetricsJson ?? string.Empty,
            userId);

        context.AnalysisRuns.Add(entity);
        await context.SaveChangesAsync();

        return MapToDto(entity);
    }

    public async Task<(int Total, IEnumerable<AnalysisRunDto> Items)> GetAllAsync(int page = 1, int pageSize = 20)
    {
        var total = (int)await context.AnalysisRuns.LongCountAsync();

        var entities = await context.AnalysisRuns
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = entities.Select(MapToDto).ToList();
        return (total, items);
    }

    public async Task<AnalysisRunDto?> GetByIdAsync(Guid id)
    {
        var entity = await context.AnalysisRuns
            .FirstOrDefaultAsync(a => a.Id == id);

        return entity != null ? MapToDto(entity) : null;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await context.AnalysisRuns.FindAsync(id);
        if (entity == null) return false;

        context.AnalysisRuns.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public void Clear()
    {
        context.AnalysisRuns.RemoveRange(context.AnalysisRuns);
        context.SaveChanges();
    }

    private static AnalysisRunDto MapToDto(Entities.AnalysisRun entity) =>
        new(
            entity.Id,
            entity.ParametersJson,
            entity.ClusterGroupsJson,
            entity.QualityMetricsJson,
            entity.CreatedById,
            entity.CreatedAt.DateTime);
}
