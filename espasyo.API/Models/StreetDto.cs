namespace espasyo.API.Models;

public record StreetResult
{
    public string? Street { get; init; }
    public string PrecinctId { get; init; } = string.Empty;
    public string PrecinctName { get; init; } = string.Empty;
}

public record GetStreetsResponse
{
    public GetStreetsResponse(IEnumerable<StreetResult>? streets)
    {
        Streets = streets ?? [];
    }

    public IEnumerable<StreetResult> Streets { get; }
}

public record CreateStreetCommand
{
    public string? Name { get; init; }
    public string PrecinctId { get; init; } = string.Empty;
}
