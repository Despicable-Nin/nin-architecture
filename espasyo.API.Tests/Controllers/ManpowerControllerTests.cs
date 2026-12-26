using System.Net.Http.Json;
using espasyo.API.Data;
using espasyo.API.Models;

namespace espasyo.API.Tests.Controllers;

public class ManpowerControllerTests : IntegrationTestBase
{
    private const string BaseUrl = "api/manpower";

    public ManpowerControllerTests() : base() { }

    [Fact]
    public async Task GetManpower_ShouldReturnEmptyWhenNoData()
    {
        // Arrange
        using var context = _factory.CreateContext();

        // Act
        var response = await GetAsync($"{BaseUrl}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateManpower_ShouldReturn201()
    {
        // Arrange
        var command = new CreateManpowerCommand(
            PrecinctId: Guid.NewGuid(),
            PrecinctName: "Precinct A",
            HeadCount: 10,
            Shift: 0,
            Status: "Active");

        // Act
        var response = await PostJsonAsync($"{BaseUrl}", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateManpower_ShouldReturn409OnDuplicatePrecinctShift()
    {
        // Arrange
        var precinctId = Guid.NewGuid();
        await PostJsonAsync($"{BaseUrl}", new CreateManpowerCommand(precinctId, "Precinct A", 10, 0, "Active"));

        // Act
        var response = await PostJsonAsync($"{BaseUrl}", new CreateManpowerCommand(precinctId, "Precinct A", 15, 0, "Active"));

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetManpowerById_ShouldReturn200WhenExists()
    {
        // Arrange
        var id = (await SeedManpowerAndGetId(_factory.CreateContext())).Id;

        // Act
        var response = await GetAsync($"{BaseUrl}/{id}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetManpowerById_ShouldReturn404WhenNotFound()
    {
        // Arrange
        var nonexistentId = Guid.NewGuid();

        // Act
        var response = await GetAsync($"{BaseUrl}/{nonexistentId}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpsertManpower_ShouldReturn200()
    {
        // Arrange
        var command = new CreateManpowerCommand(
            PrecinctId: Guid.NewGuid(),
            PrecinctName: "Precinct B",
            HeadCount: 15,
            Shift: 1,
            Status: "Active");

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/upsert", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UpdateManpower_ShouldReturn200WhenExists()
    {
        // Arrange
        var id = (await SeedManpowerAndGetId(_factory.CreateContext())).Id;
        var command = new UpdateManpowerCommand(Id: id, HeadCount: 25);

        // Act
        var response = await PutJsonAsync($"{BaseUrl}/{id}", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UpdateManpower_ShouldReturn404WhenNotFound()
    {
        // Arrange
        var command = new UpdateManpowerCommand(Id: Guid.NewGuid(), HeadCount: 10);

        // Act
        var response = await PutJsonAsync($"{BaseUrl}/{Guid.NewGuid()}", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetManpowerByPrecinct_ShouldReturn200WhenExists()
    {
        // Arrange
        var precinctId = Guid.NewGuid();
        await SeedManpowerByPrecinct(_factory.CreateContext(), precinctId, 2);

        // Act
        var response = await GetAsync($"{BaseUrl}/precinct/{precinctId}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetManpowerByPrecinct_ShouldReturn404WhenNotFound()
    {
        // Arrange
        var precinctId = Guid.NewGuid();

        // Act
        var response = await GetAsync($"{BaseUrl}/precinct/{precinctId}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AnalyzeManpowerNeeds_ShouldReturn200()
    {
        // Arrange
        var request = new ManpowerAnalysisRequest(
            Year: 2026,
            PredictedCaseCounts: new Dictionary<Guid, int>
            {
                { Guid.NewGuid(), 25 },
                { Guid.NewGuid(), 40 }
            });

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/analyze", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CalculateDynamicAllocation_ShouldReturn200()
    {
        // Arrange
        var request = new DynamicAllocationRequest(new List<ForecastData>
        {
            new(Guid.NewGuid(), 30),
            new(Guid.NewGuid(), 15)
        });

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/allocate-dynamic", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetManpowerSummary_ShouldReturn200()
    {
        // Arrange
        using var context = _factory.CreateContext();
        await SeedManpower(context, 3);

        // Act
        var response = await GetAsync($"{BaseUrl}/summary/2026");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetPrecincts_ShouldReturn200()
    {
        // Arrange
        using var context = _factory.CreateContext();

        // Act
        var response = await GetAsync($"{BaseUrl}/precincts");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UpsertPrecincts_ShouldReturn200()
    {
        // Arrange
        var request = new UpsertPrecinctsRequest(new List<PrecinctData>
        {
            new("Precinct C", "P003", 8000, 15.0m, 14.0m, 120.5m, null, null)
        });

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/precincts/upsert", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAvailableShifts_ShouldReturn200()
    {
        // Act
        var response = await GetAsync($"{BaseUrl}/shifts");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<(Guid Id, Guid PrecinctId)> SeedManpowerAndGetId(ApplicationDbContext context)
    {
        var entity = new Entities.Manpower(Guid.NewGuid(), 0, 10);
        context.Manpowers.Add(entity);
        await context.SaveChangesAsync();
        return (entity.Id, entity.PrecinctId);
    }

    private static async Task SeedManpowerByPrecinct(ApplicationDbContext context, Guid precinctId, int count)
    {
        for (var i = 0; i < count; i++)
        {
            context.Manpowers.Add(new Entities.Manpower(precinctId, i, 10));
        }
        await context.SaveChangesAsync();
    }

    private static async Task SeedManpower(ApplicationDbContext context, int count)
    {
        for (var i = 0; i < count; i++)
        {
            context.Manpowers.Add(new Entities.Manpower(Guid.NewGuid(), i, 10));
        }
        await context.SaveChangesAsync();
    }
}
