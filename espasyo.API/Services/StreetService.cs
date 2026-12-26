using espasyo.API.Data;
using espasyo.API.Entities;
using espasyo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace espasyo.API.Services;

public class StreetService(ApplicationDbContext context) : IStreetService
{
    public async Task<Models.GetStreetsResponse> GetAllAsync()
    {
        var streets = await context.Streets
            .Include(s => s.Precinct)
            .OrderBy(s => s.Name)
            .ToListAsync();

        var results = streets.Select(s => new StreetResult
        {
            Street = s.Name,
            PrecinctId = s.PrecinctCode,
            PrecinctName = s.Precinct?.Name ?? "Unknown"
        });

        return new GetStreetsResponse(results);
    }

    public async Task<StreetResult> CreateAsync(CreateStreetCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Street name is required");

        if (string.IsNullOrWhiteSpace(command.PrecinctId))
            throw new ArgumentException("Valid precinct code is required");

        // Verify precinct exists
        var precinct = await context.Precincts.FindAsync(command.PrecinctId);
        if (precinct == null)
            throw new ArgumentException($"Precinct '{command.PrecinctId}' not found");

        var street = new Street(command.PrecinctId, command.Name!);
        context.Streets.Add(street);
        await context.SaveChangesAsync();

        return new StreetResult
        {
            Street = street.Name,
            PrecinctId = street.PrecinctCode,
            PrecinctName = precinct.Name
        };
    }

    public void Clear()
    {
        context.Streets.RemoveRange(context.Streets);
        context.SaveChanges();
    }
}
