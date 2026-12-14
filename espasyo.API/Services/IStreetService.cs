namespace espasyo.API.Services;

public interface IStreetService
{
    Task<StreetDto[]> GetAllAsync();
    Task<StreetDto> CreateAsync(CreateStreetCommand command);
}
