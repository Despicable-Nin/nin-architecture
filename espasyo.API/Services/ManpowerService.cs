using espasyo.API.Models;

namespace espasyo.API.Services;

public class ManpowerService : IManpowerService
{
    private static readonly Dictionary<Guid, ManpowerDto> _manpower = new();
    private static readonly Dictionary<string, PrecinctData> _precincts = new();
    private static int _nextId = 1;

    public void Clear()
    {
        _manpower.Clear();
        _precincts.Clear();
    }

    public Task<ManpowerDto[]> GetAllAsync()
    {
        return Task.FromResult(_manpower.Values.ToArray());
    }

    public Task<ManpowerDto> GetByIdAsync(Guid id)
    {
        if (_manpower.TryGetValue(id, out var mp))
            return Task.FromResult(mp);
        return Task.FromResult<ManpowerDto>(null!);
    }

    public async Task<Guid> CreateAsync(CreateManpowerCommand command)
    {
        if (_manpower.Values.Any(m => m.PrecinctId == command.PrecinctId && m.Shift == command.Shift))
            throw new InvalidOperationException($"Manpower already exists for precinct {command.PrecinctName} with shift {command.Shift}");

        var id = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var dto = new ManpowerDto(id, command.PrecinctId, command.PrecinctName, command.HeadCount, command.Shift, command.Status, now, now);
        _manpower[id] = dto;
        return id;
    }

    public async Task<ManpowerDto> UpsertAsync(CreateManpowerCommand command)
    {
        var existing = _manpower.Values.FirstOrDefault(m => m.PrecinctId == command.PrecinctId && m.Shift == command.Shift);
        if (existing != null)
        {
            var updated = existing with
            {
                HeadCount = command.HeadCount,
                Status = command.Status,
                UpdatedAt = DateTime.UtcNow
            };
            _manpower[updated.Id] = updated;
            return updated;
        }

        var id = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var dto = new ManpowerDto(id, command.PrecinctId, command.PrecinctName, command.HeadCount, command.Shift, command.Status, now, now);
        _manpower[id] = dto;
        return dto;
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateManpowerCommand command)
    {
        if (!_manpower.TryGetValue(id, out var existing))
            return false;

        var updated = existing with
        {
            PrecinctId = command.PrecinctId ?? existing.PrecinctId,
            PrecinctName = command.PrecinctName ?? existing.PrecinctName,
            HeadCount = command.HeadCount ?? existing.HeadCount,
            Shift = command.Shift ?? existing.Shift,
            Status = command.Status ?? existing.Status,
            UpdatedAt = DateTime.UtcNow
        };
        _manpower[id] = updated;
        return true;
    }

    public Task<IEnumerable<ManpowerDto>> GetByPrecinctAsync(Guid precinctId)
    {
        return Task.FromResult(_manpower.Values.Where(m => m.PrecinctId == precinctId));
    }

    public Task<ManpowerSummary> GetSummaryAsync(int year)
    {
        var manpowers = _manpower.Values.ToArray();
        var summary = new ManpowerSummary(
            year,
            manpowers.Length,
            manpowers.Sum(m => m.HeadCount),
            manpowers.Any() ? manpowers.Average(m => m.HeadCount) : 0,
            manpowers.GroupBy(m => m.PrecinctName)
                .Select(g => new PrecinctBreakdown(g.Key, g.Sum(m => m.HeadCount)))
                .OrderByDescending(x => x.Allocation)
                .ToList()
        );
        return Task.FromResult(summary);
    }

    public Task<DynamicAllocationResponse> AnalyzeManpowerAsync(ManpowerAnalysisRequest request)
    {
        // Simplified analysis using predicted case counts
        var recommendations = request.PredictedCaseCounts
            .Select(kv => new AllocationRecommendation(
                kv.Key.ToString(),
                kv.Value,
                CalculateSimplifiedAllocation(kv.Value),
                DetermineWorkloadLevel(kv.Value),
                $"Recommended {CalculateSimplifiedAllocation(kv.Value)} officers for {kv.Value} predicted crimes based on dynamic analysis."
            ))
            .ToList();
        return Task.FromResult(new DynamicAllocationResponse(recommendations));
    }

    public Task<DynamicAllocationResponse> CalculateDynamicAllocationAsync(DynamicAllocationRequest request)
    {
        var recommendations = request.Forecasts.Select(f => new AllocationRecommendation(
            f.PrecinctId.ToString(),
            f.PredictedCount,
            CalculateSimplifiedAllocation(f.PredictedCount),
            DetermineWorkloadLevel(f.PredictedCount),
            $"Recommended {CalculateSimplifiedAllocation(f.PredictedCount)} officers for {f.PredictedCount} predicted crimes based on dynamic analysis."
        )).ToList();
        return Task.FromResult(new DynamicAllocationResponse(recommendations));
    }

    public Task<PrecinctData[]> GetPrecinctsAsync()
    {
        return Task.FromResult(_precincts.Values.ToArray());
    }

    public async Task<(int TotalProcessed, int Created, int Updated)> UpsertPrecinctsAsync(UpsertPrecinctsRequest request)
    {
        var created = 0;
        var updated = 0;

        foreach (var precinct in request.Precincts)
        {
            if (_precincts.ContainsKey(precinct.Code))
            {
                _precincts[precinct.Code] = precinct;
                updated++;
            }
            else
            {
                _precincts[precinct.Code] = precinct;
                created++;
            }
        }

        return (request.Precincts.Count, created, updated);
    }

    public Task<ShiftInfo[]> GetAvailableShiftsAsync()
    {
        var shifts = new[]
        {
            (Value: 0, Name: "Morning", DisplayName: "Morning (6:00 AM - 2:00 PM)"),
            (Value: 1, Name: "Evening", DisplayName: "Evening (2:00 PM - 10:00 PM)"),
            (Value: 2, Name: "Night", DisplayName: "Night (10:00 PM - 6:00 AM)")
        }.Select(s => new ShiftInfo(s.Value, s.Name, s.DisplayName)).ToArray();
        return Task.FromResult(shifts);
    }

    private static int CalculateSimplifiedAllocation(int predictedCrimes)
    {
        const int baseOfficers = 2;
        const double crimesPerOfficer = 10.0;
        var calculated = baseOfficers + (int)Math.Ceiling(predictedCrimes / crimesPerOfficer);
        return Math.Max(baseOfficers, Math.Min(calculated, 20));
    }

    private static string DetermineWorkloadLevel(int crimeCount) => crimeCount switch
    {
        <= 15 => "Light",
        <= 30 => "Normal",
        <= 50 => "Heavy",
        _ => "Critical"
    };
}
