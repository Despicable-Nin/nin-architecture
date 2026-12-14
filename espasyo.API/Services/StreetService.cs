using espasyo.API.Models;

namespace espasyo.API.Services;

public record StreetDto(Guid Id, string Name, string PrecinctCode, DateTime CreatedAt);

public record CreateStreetCommand(string Name, string PrecinctCode);

public class StreetService : IStreetService
{
    private static readonly Dictionary<Guid, StreetDto> _streets = new();
    private static int _nextId = 1;

    public Task<StreetDto[]> GetAllAsync()
    {
        return Task.FromResult(_streets.Values.ToArray());
    }

    public async Task<StreetDto> CreateAsync(CreateStreetCommand command)
    {
        var id = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var dto = new StreetDto(id, command.Name, command.PrecinctCode, now);
        _streets[id] = dto;
        return dto;
    }

    public void Clear()
    {
        _streets.Clear();
    }
}
