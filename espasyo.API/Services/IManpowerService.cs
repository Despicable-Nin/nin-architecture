using espasyo.API.Models;

namespace espasyo.API.Services;

public interface IManpowerService
{
    Task<ManpowerDto[]> GetAllAsync();
    Task<ManpowerDto> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateManpowerCommand command);
    Task<ManpowerDto> UpsertAsync(CreateManpowerCommand command);
    Task<bool> UpdateAsync(Guid id, UpdateManpowerCommand command);
    Task<IEnumerable<ManpowerDto>> GetByPrecinctAsync(Guid precinctId);
    Task<ManpowerSummary> GetSummaryAsync(int year);
    Task<DynamicAllocationResponse> AnalyzeManpowerAsync(ManpowerAnalysisRequest request);
    Task<DynamicAllocationResponse> CalculateDynamicAllocationAsync(DynamicAllocationRequest request);
    Task<PrecinctData[]> GetPrecinctsAsync();
    Task<(int TotalProcessed, int Created, int Updated)> UpsertPrecinctsAsync(UpsertPrecinctsRequest request);
    Task<ShiftInfo[]> GetAvailableShiftsAsync();
}
