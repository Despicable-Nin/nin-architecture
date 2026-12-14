namespace espasyo.API.Models;

public record ForecastPreferencesDto(
    string UserId,
    int DefaultHorizon = 6,
    double DefaultConfidenceLevel = 0.95,
    string DefaultModelType = "Linear",
    bool ShowEnsembleView = true,
    bool ShowHotspotTimeline = true,
    bool EnabledTimeAnimation = false,
    int PreferredTopN = 10,
    string? PreferredPrecincts = null,
    string? PreferredCrimeTypes = null)
{
    public ForecastPreferencesDto(string userId) : this(userId, 6, 0.95, "Linear", true, true, false, 10, null, null) { }
}

public record UpdatePreferencesRequest(
    int DefaultHorizon = 6,
    double DefaultConfidenceLevel = 0.95,
    string DefaultModelType = "Linear",
    bool ShowEnsembleView = true,
    bool ShowHotspotTimeline = true,
    bool EnabledTimeAnimation = false,
    int PreferredTopN = 10,
    string? PreferredPrecincts = null,
    string? PreferredCrimeTypes = null);
