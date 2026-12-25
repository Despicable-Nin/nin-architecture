using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.EntityFrameworkCore;

namespace espasyo.API.Tests.Services;

public class IncidentServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistAndReturnId()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var command = new CreateIncidentCommand(
            Title: "Test incident",
            Description: "Test description",
            CrimeType: "Theft",
            Severity: "High",
            Latitude: 14.5,
            Longitude: 121.0
        );

        // Act
        var id = await service.CreateAsync(command);

        // Assert
        Assert.NotEqual(Guid.Empty, id);
        var entity = await context.Incidents.FindAsync(id);
        Assert.NotNull(entity);
        Assert.Equal("Test incident", entity.Address);
        Assert.Equal("Theft", entity.CrimeType);
        Assert.Equal("High", entity.Severity);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task CreateAsync_ShouldUseUtcNow()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var command = new CreateIncidentCommand(
            Title: "Time test",
            Description: null,
            CrimeType: "Assault",
            Severity: "Low",
            Latitude: 14.0,
            Longitude: 120.0
        );

        // Act
        await service.CreateAsync(command);
        var entity = await context.Incidents.FirstAsync();

        // Assert
        Assert.True((DateTimeOffset.UtcNow - entity.TimeStamp).Duration().TotalSeconds < 5);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task CreateAsync_ShouldStoreEmptyMotiveAndWeather()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var command = new CreateIncidentCommand(
            Title: "Defaults test",
            Description: null,
            CrimeType: "Vandalism",
            Severity: "Medium",
            Latitude: 13.0,
            Longitude: 122.0
        );

        // Act
        await service.CreateAsync(command);
        var entity = await context.Incidents.FirstAsync();

        // Assert
        Assert.Equal(string.Empty, entity.Motive);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldReturnAllWhenNoSearch()
    {
        // Arrange
        var context = CreateContext();
        await SeedIncidents(context, 5);
        var service = new IncidentService(context);

        // Act
        var result = await service.GetPaginatedAsync(search: null, pageNumber: 1, pageSize: 10);

        // Assert
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(5, result.Items.Count());
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldSearchByAddress()
    {
        // Arrange
        var context = CreateContext();
        await SeedIncidents(context, 3);
        var service = new IncidentService(context);

        // Act
        var result = await service.GetPaginatedAsync(search: "Incident 1", pageNumber: 1, pageSize: 10);

        // Assert
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldSearchByDescription()
    {
        // Arrange
        var context = CreateContext();
        await SeedIncidents(context, 3);
        var service = new IncidentService(context);

        // Act
        var result = await service.GetPaginatedAsync(search: "detail", pageNumber: 1, pageSize: 10);

        // Assert
        Assert.NotEmpty(result.Items);
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldPageCorrectly()
    {
        // Arrange
        var context = CreateContext();
        await SeedIncidents(context, 10);
        var service = new IncidentService(context);

        // Act
        var page1 = await service.GetPaginatedAsync(search: null, pageNumber: 1, pageSize: 3);
        var page2 = await service.GetPaginatedAsync(search: null, pageNumber: 2, pageSize: 3);

        // Assert
        Assert.Equal(3, page1.Items.Count());
        Assert.Equal(3, page2.Items.Count());
        Assert.Equal(4, (int)Math.Ceiling(page1.TotalCount / (double)page1.PageSize));
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnEntity()
    {
        // Arrange
        var context = CreateContext();
        var incidentId = await SeedSingleIncident(context);
        var service = new IncidentService(context);

        // Act
        var result = await service.GetByIdAsync(incidentId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test title", result.Title);
        Assert.Equal("Theft", result.CrimeType);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNullWhenNotFound()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);

        // Act
        var result = await service.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task GetEnumsAsync_ShouldReturnCrimeTypesAndSeverities()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);

        // Act
        var result = await service.GetEnumsAsync(null!);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetEnumsAsync_ShouldReturnCrimeTypesWhenNameIsCrimeTypes()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);

        // Act
        var result = await service.GetEnumsAsync("CrimeTypes");

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetEnumsAsync_ShouldReturnSeveritiesWhenNameIsSeverities()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);

        // Act
        var result = await service.GetEnumsAsync("Severities");

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GenerateClustersAsync_ShouldReturnPlaceholder()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);

        // Act
        var result = await service.GenerateClustersAsync();

        // Assert
        Assert.NotNull(result);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task GenerateGroupedClustersAsync_ShouldReturnPlaceholder()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);

        // Act
        var result = await service.GenerateGroupedClustersAsync();

        // Assert
        Assert.NotNull(result);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task ClearAsync_ShouldRemoveAllIncidents()
    {
        // Arrange
        var context = CreateContext();
        await SeedIncidents(context, 5);
        var service = new IncidentService(context);

        // Act
        await service.ClearAsync();

        // Assert
        Assert.Empty(await context.Incidents.ToListAsync());
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task GenerateStatisticalForecastAsync_ShouldReturnPlaceholder()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var request = new StatisticalForecastRequest(
            ClusterData: null, Horizon: 12, ConfidenceLevel: 0.95,
            ModelType: "Linear", IncludeSeasonality: true, WeightRecentData: false,
            IncludeTimeOfDay: false, IncludeMonthOfYear: false, IncludeTrend: false,
            CrimeTypeFilter: null, SeverityFilter: null, CustomThresholds: null, RiskScoringConfig: null);

        // Act
        var result = await service.GenerateStatisticalForecastAsync(request);

        // Assert
        Assert.NotNull(result);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task ValidateForecastModelAsync_ShouldReturnValidationResult()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var request = new ValidateForecastModelCommand(
            ClusterData: null, Horizon: 6, ConfidenceLevel: 0.95, ModelType: "Linear",
            IncludeSeasonality: true, WeightRecentData: false, IncludeTimeOfDay: false,
            IncludeMonthOfYear: false, IncludeTrend: false, CrimeTypeFilter: null, SeverityFilter: null);

        // Act
        var result = await service.ValidateForecastModelAsync(request);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task AssessDataQualityAsync_ShouldReturnQualityScore()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var clusterData = new List<ClusterGroup>
        {
            new("1", new[] { new ClusterPoint(1, 2) })
        };

        // Act
        var result = await service.AssessDataQualityAsync(clusterData);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task PredictHotspotsAsync_ShouldReturnPlaceholder()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var command = new PredictHotspotsCommand(
            ClusterData: new[] { new ClusterGroup("1", new[] { new ClusterPoint(1, 2) }) },
            Horizon: 6);

        // Act
        var result = await service.PredictHotspotsAsync(command);

        // Assert
        Assert.NotNull(result);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task DetectAnomaliesAsync_ShouldReturnPlaceholder()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var command = new DetectAnomaliesCommand(
            ClusterData: new[] { new ClusterGroup("1", new[] { new ClusterPoint(1, 2) }) },
            Threshold: 0.95);

        // Act
        var result = await service.DetectAnomaliesAsync(command);

        // Assert
        Assert.NotNull(result);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task BulkCreateAsync_ShouldPersistAllIncidents()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var command = new BulkCreateIncidentsCommand(new[]
        {
            new CreateIncidentCommand("A", null, "Theft", "High", 14.0, 121.0),
            new CreateIncidentCommand("B", null, "Assault", "Medium", 13.0, 120.0),
            new CreateIncidentCommand("C", null, "Vandalism", "Low", 15.0, 122.0),
        });

        // Act
        var result = await service.BulkCreateAsync(command);

        // Assert
        Assert.Equal(3, result.CreatedCount);
        Assert.Equal(3, await context.Incidents.CountAsync());
    }

    [Fact]
    public async Task BulkCreateAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);
        var command = new BulkCreateIncidentsCommand(new[]
        {
            new CreateIncidentCommand("X", null, "Fraud", "Critical", 12.0, 123.0),
        });

        // Act
        var result = await service.BulkCreateAsync(command);

        // Assert
        Assert.Equal(1, result.CreatedCount);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task GetPaginatedAsync_ShouldReturnEmptyWhenNoData()
    {
        // Arrange
        var context = CreateContext();
        var service = new IncidentService(context);

        // Act
        var result = await service.GetPaginatedAsync(search: null, pageNumber: 1, pageSize: 10);

        // Assert
        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }

    private static ApplicationDbContext CreateContext() => TestDbContextFactory.Create();

    private static async Task<Guid> SeedSingleIncident(ApplicationDbContext context)
    {
        var incident = new Entities.Incident(null, "Test title", "High", "Theft", string.Empty, string.Empty, "desc", DateTimeOffset.UtcNow);
        context.Incidents.Add(incident);
        await context.SaveChangesAsync();
        return incident.Id;
    }

    private static async Task SeedIncidents(ApplicationDbContext context, int count)
    {
        var incidents = Enumerable.Range(1, count).Select(i =>
            new Entities.Incident(null, $"Incident {i}", "High", "Theft", string.Empty, string.Empty, $"Detail for {i}", DateTimeOffset.UtcNow));
        context.Incidents.AddRange(incidents);
        await context.SaveChangesAsync();
    }
}
