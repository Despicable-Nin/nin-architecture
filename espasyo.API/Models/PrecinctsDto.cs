namespace espasyo.API.Models;

public record PrecinctStreetsResponse(
    string Code,
    string Name,
    int StreetCount,
    List<string> Streets);

public record AllPrecinctStreetsResponse(
    List<PrecinctStreetsSummary> Precincts);

public record PrecinctStreetsSummary(
    string Code,
    string Name,
    int StreetCount,
    List<string> Streets);
