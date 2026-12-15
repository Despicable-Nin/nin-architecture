namespace espasyo.API.Services;

public interface IStreetService
{
    Task<Models.GetStreetsResponse> GetAllAsync();
    Task<Models.StreetResult> CreateAsync(Models.CreateStreetCommand command);
}
