using espasyo.API.Data;
using espasyo.API.Entities;
using espasyo.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace espasyo.API.Services;

public class PrecinctsService(ApplicationDbContext context, IHostEnvironment environment) : IPrecinctsService
{
    private static readonly Dictionary<string, string> PrecinctFileMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ALB"] = "Alabang.json",
        ["AAL"] = "Ayala_Alabang.json",
        ["SUC"] = "Sucat.json",
        ["POB"] = "Poblacion.json",
        ["PUT"] = "Putatan.json",
        ["TUN"] = "Tunasan.json",
        ["CUP"] = "Cupang.json",
        ["BAY"] = "Bayanan.json",
        ["BUL"] = "Buli.json",
    };

    private static readonly Dictionary<string, string> CodeToName = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ALB"] = "Alabang",
        ["AAL"] = "Ayala Alabang",
        ["SUC"] = "Sucat",
        ["POB"] = "Poblacion",
        ["PUT"] = "Putatan",
        ["TUN"] = "Tunasan",
        ["CUP"] = "Cupang",
        ["BAY"] = "Bayanan",
        ["BUL"] = "Buli",
    };

    private string GetStreetsDirectory()
    {
        if (string.IsNullOrEmpty(environment.ContentRootPath))
            return null;

        var path = Path.Combine(environment.ContentRootPath, "Data", "Streets");
        if (!Directory.Exists(path))
        {
            path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Streets");
        }
        return path;
    }

    private async Task SeedFromJsonFilesAsync()
    {
        // Skip seeding if precincts already exist
        if (await context.Precincts.AnyAsync())
            return;

        var streetsDir = GetStreetsDirectory();
        if (!Directory.Exists(streetsDir))
            return;

        var jsonOptions = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        foreach (var kvp in PrecinctFileMap)
        {
            var code = kvp.Key;
            var fileName = kvp.Value;
            var name = CodeToName[code];

            // Upsert precinct
            var existingPrecinct = await context.Precincts.FindAsync(code);
            if (existingPrecinct == null)
            {
                context.Precincts.Add(new Precinct(code, name));
            }
            else
            {
                existingPrecinct.UpdateName(name);
            }

            // Load streets from JSON file
            var filePath = Path.Combine(streetsDir, fileName);
            if (!System.IO.File.Exists(filePath))
                continue;

            var json = await System.IO.File.ReadAllTextAsync(filePath);
            var streetEntries = System.Text.Json.JsonSerializer.Deserialize<List<StreetEntry>>(json, jsonOptions);

            foreach (var entry in streetEntries ?? [])
            {
                if (string.IsNullOrWhiteSpace(entry.Street))
                    continue;

                // Check if street already exists for this precinct
                var existingStreet = await context.Streets
                    .FirstOrDefaultAsync(s => s.Name == entry.Street && s.PrecinctCode == code);

                if (existingStreet == null)
                {
                    context.Streets.Add(new Street(code, entry.Street));
                }
            }
        }

        await context.SaveChangesAsync();
    }

    public async Task<List<PrecinctStreetsSummary>> GetAllPrecinctStreetsAsync()
    {
        await SeedFromJsonFilesAsync();

        // Enrich with street counts and names
        var streets = await context.Streets.ToListAsync();
        var streetsByPrecinct = streets
            .GroupBy(s => s.PrecinctCode)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(s => s.Name).Select(s => s.Name).ToList()
            );

        var precincts = await context.Precincts
            .OrderBy(p => p.Code)
            .ToListAsync();

        return precincts.Select(p =>
        {
            if (streetsByPrecinct.TryGetValue(p.Code, out var streets))
            {
                return new PrecinctStreetsSummary(p.Code, p.Name, streets.Count, streets);
            }
            return new PrecinctStreetsSummary(p.Code, p.Name, 0, new List<string>());
        }).ToList();
    }

    public async Task<PrecinctStreetsResponse> GetPrecinctStreetsAsync(string code)
    {
        var codeUpper = code.ToUpperInvariant();

        if (!CodeToName.TryGetValue(codeUpper, out var name))
            throw new KeyNotFoundException($"Precinct with code '{code}' not found. Valid codes: {string.Join(", ", CodeToName.Keys)}");

        await SeedFromJsonFilesAsync();

        // Verify precinct exists in database
        var precinct = await context.Precincts.FindAsync(codeUpper);
        if (precinct == null)
            throw new KeyNotFoundException($"Precinct with code '{code}' not found. Valid codes: {string.Join(", ", CodeToName.Keys)}");

        var streets = await context.Streets
            .Where(s => s.PrecinctCode == codeUpper)
            .OrderBy(s => s.Name)
            .Select(s => s.Name)
            .ToListAsync();

        return new PrecinctStreetsResponse(codeUpper, name, streets.Count, streets);
    }

    private record StreetEntry(string Street);
}
