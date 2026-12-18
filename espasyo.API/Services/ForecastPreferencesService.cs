using espasyo.API.Data;
using espasyo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace espasyo.API.Services;

public class ForecastPreferencesService(ApplicationDbContext context) : IForecastPreferencesService
{
    public async Task<ForecastPreferencesDto> GetAsync(string userId)
    {
        var entity = await context.UserForecastPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (entity == null)
        {
            entity = new Entities.UserForecastPreference(userId);
            return MapToDto(entity);
        }

        return MapToDto(entity);
    }

    public async Task<ForecastPreferencesDto> UpdateAsync(string userId, UpdatePreferencesRequest request)
    {
        var entity = await context.UserForecastPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (entity == null)
        {
            entity = new Entities.UserForecastPreference(userId);
            context.UserForecastPreferences.Add(entity);
        }

        entity.DefaultHorizon = request.DefaultHorizon;
        entity.DefaultConfidenceLevel = request.DefaultConfidenceLevel;
        entity.DefaultModelType = request.DefaultModelType;
        entity.ShowEnsembleView = request.ShowEnsembleView;
        entity.ShowHotspotTimeline = request.ShowHotspotTimeline;
        entity.EnabledTimeAnimation = request.EnabledTimeAnimation;
        entity.PreferredTopN = request.PreferredTopN;
        entity.PreferredPrecincts = request.PreferredPrecincts;
        entity.PreferredCrimeTypes = request.PreferredCrimeTypes;

        await context.SaveChangesAsync();

        return MapToDto(entity);
    }

    private static ForecastPreferencesDto MapToDto(Entities.UserForecastPreference entity) =>
        new(
            entity.UserId,
            entity.DefaultHorizon,
            entity.DefaultConfidenceLevel,
            entity.DefaultModelType,
            entity.ShowEnsembleView,
            entity.ShowHotspotTimeline,
            entity.EnabledTimeAnimation,
            entity.PreferredTopN,
            entity.PreferredPrecincts,
            entity.PreferredCrimeTypes);
}
