using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using espasyo.API.Data;
using espasyo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace espasyo.API.Tests.Controllers;

public class IncidentControllerTests : IntegrationTestBase
{
    private const string BaseUrl = "api/incident";

    public IncidentControllerTests() : base() { }

    [Fact]
    public async Task Post_ShouldCreateIncidentAndReturn201()
    {
        // Arrange
        var command = new CreateIncidentCommand(
            Title: "Test incident",
            Description: "Test description",
            CrimeType: "Theft",
            Severity: "High",
            Latitude: 14.5,
            Longitude: 121.0);

        // Act
        var response = await PostJsonAsync($"{BaseUrl}", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Post_ShouldReturn400ForMissingTitle()
    {
        // Arrange
        var command = new CreateIncidentCommand(
            Title: "",
            Description: "Test description",
            CrimeType: "Theft",
            Severity: "High",
            Latitude: 14.5,
            Longitude: 121.0);

        // Act
        var response = await PostJsonAsync($"{BaseUrl}", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPaginated_ShouldReturnIncidents()
    {
        // Arrange
        await _factory.CreateContext().Incidents.AddAsync(new Entities.Incident(null, "Search test", "High", "Theft", string.Empty, string.Empty, "desc", DateTimeOffset.UtcNow));
        await _factory.CreateContext().SaveChangesAsync();

        // Act
        var response = await GetAsync($"{BaseUrl}?search=Search");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ShouldReturnIncident()
    {
        // Arrange
        var context = _factory.CreateContext();
        await context.Incidents.AddAsync(new Entities.Incident(null, "GetById test", "High", "Theft", string.Empty, string.Empty, "desc", DateTimeOffset.UtcNow));
        await context.SaveChangesAsync();
        var incidentId = (await context.Incidents.FirstAsync<Entities.Incident>()).Id;

        // Act
        var response = await GetAsync($"{BaseUrl}/{incidentId}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ShouldReturn404WhenNotFound()
    {
        // Arrange
        var nonexistentId = Guid.NewGuid();

        // Act
        var response = await GetAsync($"{BaseUrl}/{nonexistentId}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetEnums_ShouldReturnEnums()
    {
        // Act
        var response = await GetAsync($"{BaseUrl}/enums");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task BulkCreate_ShouldCreateMultipleIncidents()
    {
        // Arrange
        var command = new BulkCreateIncidentsCommand(new[]
        {
            new CreateIncidentCommand("Bulk 1", "desc", "Theft", "High", 14.0, 121.0),
            new CreateIncidentCommand("Bulk 2", "desc", "Assault", "Medium", 15.0, 120.0)
        });

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/bulk", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GenerateClusters_ShouldReturnPlaceholder()
    {
        // Arrange
        using var context = _factory.CreateContext();

        // Act
        var response = await PutJsonAsync($"{BaseUrl}/clusters", new {});

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GenerateGroupedClusters_ShouldReturnPlaceholder()
    {
        // Arrange
        using var context = _factory.CreateContext();

        // Act
        var response = await PutJsonAsync($"{BaseUrl}/grouped-clusters", new {});

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ShouldReturn204()
    {
        // Arrange
        using var context = _factory.CreateContext();

        // Act
        var response = await DeleteAsync($"{BaseUrl}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task GenerateStatisticalForecast_ShouldReturn200()
    {
        // Arrange
        var request = new StatisticalForecastRequest(
            ClusterData: null, Horizon: 6, ConfidenceLevel: 0.95, ModelType: "Linear",
            IncludeSeasonality: true, WeightRecentData: false, IncludeTimeOfDay: false,
            IncludeMonthOfYear: false, IncludeTrend: false, CrimeTypeFilter: null, SeverityFilter: null, CustomThresholds: null, RiskScoringConfig: null);

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/forecast/statistical", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ValidateForecastModel_ShouldReturn200()
    {
        // Arrange
        var request = new ValidateForecastModelCommand(
            ClusterData: null, Horizon: 6, ConfidenceLevel: 0.95, ModelType: "Linear",
            IncludeSeasonality: true, WeightRecentData: false, IncludeTimeOfDay: false,
            IncludeMonthOfYear: false, IncludeTrend: false, CrimeTypeFilter: null, SeverityFilter: null);

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/forecast/validate", request);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AssessDataQuality_ShouldReturn200()
    {
        // Arrange
        var clusterData = new List<ClusterGroup>
        {
            new("1", new[] { new ClusterPoint(1.0, 2.0) })
        };

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/forecast/assess-data-quality", clusterData);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PredictHotspots_ShouldReturn200()
    {
        // Arrange
        var command = new PredictHotspotsCommand(
            ClusterData: new[] { new ClusterGroup("1", new[] { new ClusterPoint(1.0, 2.0) }) },
            Horizon: 6);

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/forecast/hotspots", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DetectAnomalies_ShouldReturn200()
    {
        // Arrange
        var command = new DetectAnomaliesCommand(
            ClusterData: new[] { new ClusterGroup("1", new[] { new ClusterPoint(1.0, 2.0) }) },
            Threshold: 0.95);

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/anomalies", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_ShouldReturn400ForInvalidModel()
    {
        // Arrange - CreateIncidentCommand requires non-empty Title, CrimeType, Severity

        // Act
        var command = new CreateIncidentCommand(
            Title: "",
            Description: "desc",
            CrimeType: "Theft",
            Severity: "High",
            Latitude: 14.0,
            Longitude: 121.0);

        var response = await PostJsonAsync($"{BaseUrl}", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task BulkCreate_ShouldReturnBadRequestForEmptyList()
    {
        // Arrange
        var command = new BulkCreateIncidentsCommand(new List<CreateIncidentCommand>());

        // Act
        var response = await PostJsonAsync($"{BaseUrl}/bulk", command);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPaginated_ShouldReturnAllWithNoSearch()
    {
        // Arrange
        await _factory.CreateContext().Incidents.AddAsync(new Entities.Incident(null, "Item 1", "High", "Theft", string.Empty, string.Empty, "desc", DateTimeOffset.UtcNow));
        await _factory.CreateContext().Incidents.AddAsync(new Entities.Incident(null, "Item 2", "Medium", "Assault", string.Empty, string.Empty, "desc", DateTimeOffset.UtcNow));
        await _factory.CreateContext().SaveChangesAsync();

        // Act
        var response = await GetAsync($"{BaseUrl}?search=&pageNumber=1&pageSize=10");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetPaginated_ShouldReturnEmptyWhenNoData()
    {
        // Arrange
        using var context = _factory.CreateContext();

        // Act
        var response = await GetAsync($"{BaseUrl}?search=&pageNumber=1&pageSize=10");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GenerateStatisticalForecast_ShouldReturnBadRequestForInvalidModel()
    {
        // Arrange - send an invalid body that won't bind properly

        // Act
        var response = await PostJsonAsync<object>($"{BaseUrl}/forecast/statistical", null!);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }
}
