using espasyo.API.Models;

namespace espasyo.API.Services;

public class ForecastPreferencesService : IForecastPreferencesService
{
    private static readonly Dictionary<string, ForecastPreferencesDto> _preferences = new();

    public Task<ForecastPreferencesDto> GetAsync(string userId)
    {
        if (!_preferences.TryGetValue(userId, out var prefs))
        {
            prefs = new ForecastPreferencesDto(userId);
            _preferences[userId] = prefs;
        }
        return Task.FromResult(prefs);
    }

    public Task<ForecastPreferencesDto> UpdateAsync(string userId, UpdatePreferencesRequest request)
    {
        if (!_preferences.TryGetValue(userId, out var prefs))
        {
            prefs = new ForecastPreferencesDto(userId);
            _preferences[userId] = prefs;
        }

        prefs = prefs with
        {
            DefaultHorizon = request.DefaultHorizon,
            DefaultConfidenceLevel = request.DefaultConfidenceLevel,
            DefaultModelType = request.DefaultModelType,
            ShowEnsembleView = request.ShowEnsembleView,
            ShowHotspotTimeline = request.ShowHotspotTimeline,
            EnabledTimeAnimation = request.EnabledTimeAnimation,
            PreferredTopN = request.PreferredTopN,
            PreferredPrecincts = request.PreferredPrecincts,
            PreferredCrimeTypes = request.PreferredCrimeTypes
        };

        _preferences[userId] = prefs;
        return Task.FromResult(prefs);
    }
}
