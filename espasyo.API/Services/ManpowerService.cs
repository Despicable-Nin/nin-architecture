using espasyo.API.Data;
using espasyo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace espasyo.API.Services;

public class ManpowerService(ApplicationDbContext context) : IManpowerService
{
    public async Task<ManpowerDto[]> GetAllAsync()
    {
        var entities = await context.Manpowers.ToListAsync();
        return entities.Select(MapToDto).ToArray();
    }

    public async Task<ManpowerDto> GetByIdAsync(Guid id)
    {
        var entity = await context.Manpowers.FindAsync(id);
        if (entity == null) return null!;
        return MapToDto(entity);
    }

    public async Task<Guid> CreateAsync(CreateManpowerCommand command)
    {
        var exists = await context.Manpowers
            .AnyAsync(m => m.PrecinctId == command.PrecinctId && m.Shift == command.Shift);

        if (exists)
            throw new InvalidOperationException($"Manpower already exists for precinct {command.PrecinctName} with shift {command.Shift}");

        var entity = new Entities.Manpower(command.PrecinctId, command.Shift, command.HeadCount);
        context.Manpowers.Add(entity);
        await context.SaveChangesAsync();

        return entity.Id;
    }

    public async Task<ManpowerDto> UpsertAsync(CreateManpowerCommand command)
    {
        var existing = await context.Manpowers
            .FirstOrDefaultAsync(m => m.PrecinctId == command.PrecinctId && m.Shift == command.Shift);

        if (existing != null)
        {
            existing.UpdateHeadCount(command.HeadCount);
            await context.SaveChangesAsync();
            return MapToDto(existing);
        }

        var entity = new Entities.Manpower(command.PrecinctId, command.Shift, command.HeadCount);
        context.Manpowers.Add(entity);
        await context.SaveChangesAsync();

        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateManpowerCommand command)
    {
        var existing = await context.Manpowers.FindAsync(id);
        if (existing == null) return false;

        if (command.PrecinctId.HasValue)
            existing.UpdateHeadCount(command.HeadCount ?? existing.HeadCount);

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ManpowerDto>> GetByPrecinctAsync(Guid precinctId)
    {
        var entities = await context.Manpowers
            .Where(m => m.PrecinctId == precinctId)
            .ToListAsync();

        return entities.Select(MapToDto);
    }

    public async Task<ManpowerSummary> GetSummaryAsync(int year)
    {
        var manpowers = await context.Manpowers.ToListAsync();

        var breakdown = manpowers
            .GroupBy(m => m.PrecinctId.ToString())
            .Select(g => new PrecinctBreakdown(g.Key, g.Sum(m => m.HeadCount)))
            .OrderByDescending(x => x.Allocation)
            .ToList();

        return new ManpowerSummary(
            year,
            manpowers.Count,
            manpowers.Sum(m => m.HeadCount),
            manpowers.Any() ? manpowers.Average(m => (double)m.HeadCount) : 0,
            breakdown);
    }

    public Task<DynamicAllocationResponse> AnalyzeManpowerAsync(ManpowerAnalysisRequest request)
    {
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

    public async Task<PrecinctData[]> GetPrecinctsAsync()
    {
        var entities = await context.PrecinctMetadatas.ToListAsync();
        return entities.Select(MapToPrecinctData).ToArray();
    }

    public async Task<(int TotalProcessed, int Created, int Updated)> UpsertPrecinctsAsync(UpsertPrecinctsRequest request)
    {
        var created = 0;
        var updated = 0;

        foreach (var precinct in request.Precincts)
        {
            var existing = await context.PrecinctMetadatas.FindAsync(precinct.Code);
            if (existing != null)
            {
                existing.Name = precinct.Name ?? existing.Name;
                existing.Population = precinct.Population ?? existing.Population;
                existing.AreaKm2 = precinct.AreaKm2 ?? existing.AreaKm2;
                existing.Latitude = precinct.Latitude ?? existing.Latitude;
                existing.Longitude = precinct.Longitude ?? existing.Longitude;
                existing.Description = precinct.Description ?? existing.Description;
                existing.ContactInfo = precinct.ContactInfo ?? existing.ContactInfo;
                updated++;
            }
            else
            {
                context.PrecinctMetadatas.Add(new Entities.PrecinctMetadata
                {
                    Code = precinct.Code,
                    Name = precinct.Name ?? string.Empty,
                    Population = precinct.Population,
                    AreaKm2 = precinct.AreaKm2,
                    Latitude = precinct.Latitude,
                    Longitude = precinct.Longitude,
                    Description = precinct.Description,
                    ContactInfo = precinct.ContactInfo
                });
                created++;
            }
        }

        await context.SaveChangesAsync();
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

    public void Clear()
    {
        context.PrecinctMetadatas.RemoveRange(context.PrecinctMetadatas);
        context.Manpowers.RemoveRange(context.Manpowers);
    }

    private static ManpowerDto MapToDto(Entities.Manpower entity) =>
        new(
            entity.Id,
            entity.PrecinctId,
            string.Empty, // PrecinctName — not stored in local entity
            entity.HeadCount,
            entity.Shift,
            entity.Status,
            entity.LastUpdated.DateTime,
            entity.LastUpdated.DateTime);

    private static PrecinctData MapToPrecinctData(Entities.PrecinctMetadata entity) =>
        new(
            entity.Name,
            entity.Code,
            entity.Population,
            entity.AreaKm2,
            entity.Latitude,
            entity.Longitude,
            entity.Description,
            entity.ContactInfo);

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
