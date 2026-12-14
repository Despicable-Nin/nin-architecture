using espasyo.API.Models;

namespace espasyo.API.Services;

public interface IAnalysisRunService
{
    Task<AnalysisRunDto> CreateAsync(CreateAnalysisRunRequest request, string userId = "system");
    Task<(int Total, IEnumerable<AnalysisRunDto> Items)> GetAllAsync(int page = 1, int pageSize = 20);
    Task<AnalysisRunDto?> GetByIdAsync(Guid id);
    Task<bool> DeleteAsync(Guid id);
    void Clear();
}
