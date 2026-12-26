using System.Net.Http.Json;
using espasyo.API.Data;
using espasyo.API.Models;

namespace espasyo.API.Tests.Controllers;

public class ForecastRunControllerTests : IntegrationTestBase
{
    private const string BaseUrl = "api/forecastrun";

    public ForecastRunControllerTests() : base() { }

    [Fact]
    public async Task SaveForecastRun_ShouldCreateAndReturn201()
    {
        var command = new SaveForecastRunCommand(Name: "Test forecast", ParametersJson: "{}");
        var response = await PostJsonAsync($"{BaseUrl}", command);
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetForecastRuns_ShouldReturnEmptyWhenNoData()
    {
        using var context = _factory.CreateContext();
        var response = await GetAsync($"{BaseUrl}?page=1&pageSize=20");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SaveForecastRun_ShouldReturnBadRequestForEmptyName()
    {
        var command = new SaveForecastRunCommand(Name: "", ParametersJson: "{}");
        var response = await PostJsonAsync($"{BaseUrl}", command);
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetForecastRuns_ShouldReturnSeededData()
    {
        using var context = _factory.CreateContext();
        await SeedForecastRun(context);
        var response = await GetAsync($"{BaseUrl}?page=1&pageSize=20");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DeleteForecastRun_ShouldReturn204WhenExists()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        var response = await DeleteAsync($"{BaseUrl}/{runId}");
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task DeleteForecastRun_ShouldReturn404WhenNotFound()
    {
        var nonexistentId = Guid.NewGuid();
        var response = await DeleteAsync($"{BaseUrl}/{nonexistentId}");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetForecastResults_ShouldReturnResultsWhenExist()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        using var context = _factory.CreateContext();
        context.ForecastResults.Add(new Entities.ForecastResult(
            forecastRunId: runId,
            precinctName: "Test",
            crimeType: "Theft",
            clusterId: 1,
            month: 1,
            year: 2026,
            predictedValue: 100,
            lowerBound: 80,
            upperBound: 120,
            confidence: 0.95,
            riskLevel: "High",
            trend: "Up"));
        await context.SaveChangesAsync();
        var response = await GetAsync($"{BaseUrl}/{runId}/results");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetForecastResults_ShouldReturn404WhenNoResults()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        var response = await GetAsync($"{BaseUrl}/{runId}/results");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetSpatialData_ShouldReturn200()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        var response = await GetAsync($"{BaseUrl}/{runId}/spatial-data");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetTimeOfDayData_ShouldReturn200()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        var response = await GetAsync($"{BaseUrl}/{runId}/time-of-day-data");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetTimeOfDayData_ShouldReturn404WhenNotFound()
    {
        var response = await GetAsync($"{BaseUrl}/{Guid.NewGuid()}/time-of-day-data");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetMonthlyRiskPeriods_ShouldReturn404WhenNoResults()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        var response = await GetAsync($"{BaseUrl}/{runId}/monthly-risk-periods");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetHistoricalData_ShouldReturn200()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        var response = await GetAsync($"{BaseUrl}/{runId}/historical-data");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetHistoricalData_ShouldReturn404WhenNotFound()
    {
        var response = await GetAsync($"{BaseUrl}/{Guid.NewGuid()}/historical-data");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task EvaluateForecastRun_ShouldReturn200()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        var response = await GetAsync($"{BaseUrl}/{runId}/evaluate");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task EvaluateForecastRun_ShouldReturnBadRequestWhenNotFound()
    {
        var response = await GetAsync($"{BaseUrl}/{Guid.NewGuid()}/evaluate");
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SaveSnapshot_ShouldCreate201()
    {
        var runId = (await SeedForecastRunAndGetId(_factory.CreateContext())).Id;
        var command = new SaveForecastSnapshotCommand(runId, "{}");
        var response = await PostJsonAsync($"{BaseUrl}/snapshot", command);
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
    }

    private static async Task<(Guid Id, string Name)> SeedForecastRunAndGetId(ApplicationDbContext context)
    {
        var entity = new Entities.ForecastRun(
            precinctId: Guid.Empty, precinctName: "Unknown", horizon: 6,
            confidenceLevel: 0.95, modelType: "Linear", generatedById: "system", name: "Seed test");
        context.ForecastRuns.Add(entity);
        await context.SaveChangesAsync();
        return (entity.Id, entity.Name);
    }

    private static async Task SeedForecastRun(ApplicationDbContext context) =>
        await SeedForecastRunAndGetId(context);
}
