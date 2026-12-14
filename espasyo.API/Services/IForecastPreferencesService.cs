using espasyo.API.Models;

namespace espasyo.API.Services;

public interface IForecastPreferencesService
{
    Task<ForecastPreferencesDto> GetAsync(string userId);
    Task<ForecastPreferencesDto> UpdateAsync(string userId, UpdatePreferencesRequest request);
}
