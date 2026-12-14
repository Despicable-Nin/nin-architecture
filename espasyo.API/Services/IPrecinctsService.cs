using espasyo.API.Models;

namespace espasyo.API.Services;

public interface IPrecinctsService
{
    Task<List<PrecinctStreetsSummary>> GetAllPrecinctStreetsAsync();
    Task<PrecinctStreetsResponse> GetPrecinctStreetsAsync(string code);
}
