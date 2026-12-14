using espasyo.API.Models;

namespace espasyo.API.Services;

public class PrecinctsService : IPrecinctsService
{
    private static readonly Dictionary<string, string> PrecinctFileMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ALB"] = "Alabang",
        ["AAL"] = "Ayala_Alabang",
        ["SUC"] = "Sucat",
        ["POB"] = "Poblacion",
        ["PUT"] = "Putatan",
        ["TUN"] = "Tunasan",
        ["CUP"] = "Cupang",
        ["BAY"] = "Bayanan",
        ["BUL"] = "Buli",
    };

    private static readonly Dictionary<string, List<string>> _streetCache = new()
    {
        ["ALB"] = new() { "Main Road", "Side Street A", "Side Street B" },
        ["AAL"] = new() { "Ayala Avenue", "Alabang-Zapote Road" },
        ["SUC"] = new() { "Sucat Main Road", "Poblacion Road" },
        ["POB"] = new() { "Poblacion Center", "Market Road" },
        ["PUT"] = new() { "Putatan Main Road", "Barangay Hall Road" },
        ["TUN"] = new() { "Tunasan Main Road", "Lake Road" },
        ["CUP"] = new() { "Cupang Main Road" },
        ["BAY"] = new() { "Bayanan Main Road" },
        ["BUL"] = new() { "Buli Main Road" },
    };

    public Task<List<PrecinctStreetsSummary>> GetAllPrecinctStreetsAsync()
    {
        var result = PrecinctFileMap.Select(kvp => new PrecinctStreetsSummary(
            kvp.Key,
            kvp.Value,
            _streetCache.TryGetValue(kvp.Key, out var streets) ? streets.Count : 0,
            _streetCache.TryGetValue(kvp.Key, out var s2) ? s2 : new()
        )).ToList();
        return Task.FromResult(result);
    }

    public Task<PrecinctStreetsResponse> GetPrecinctStreetsAsync(string code)
    {
        var codeUpper = code.ToUpperInvariant();
        if (!PrecinctFileMap.TryGetValue(codeUpper, out var name))
            throw new KeyNotFoundException($"Precinct with code '{code}' not found. Valid codes: {string.Join(", ", PrecinctFileMap.Keys)}");

        var streets = _streetCache.TryGetValue(codeUpper, out var s) ? s : new();
        return Task.FromResult(new PrecinctStreetsResponse(codeUpper, name, streets.Count, streets));
    }
}
