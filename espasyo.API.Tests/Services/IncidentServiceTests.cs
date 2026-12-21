using Microsoft.EntityFrameworkCore;
using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;

namespace espasyo.API.Tests.Services;

public class IncidentServiceTests : IDisposable
{
    private ApplicationDbContext _context = null!;
    private IncidentService _service = null!;

    public IncidentServiceTests()
    {
        _context = TestDbContextFactory.Create();
        _service = new IncidentService(_context);
    }

    public void Dispose()
    {
        TestDbContextFactory.Destroy(_context);
        GC.SuppressFinalize(this);
    }

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_WithValidCommand_ReturnsGuidId()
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
        var result = await _service.CreateAsync(command);

        // Assert
        Assert.NotEqual(Guid.Empty, result);

        // Verify persisted
        var entity = await _context.Incidents.FindAsync(result);
        Assert.NotNull(entity);
        Assert.Equal("Test incident", entity.Address);
        Assert.Equal("Theft", entity.CrimeType);
        Assert.Equal("High", entity.Severity);
    }

    [Fact]
    public async Task CreateAsync_ReturnsDtoWithCorrectMapping()
    {
        // Arrange
        var command = new CreateIncidentCommand(
            Title: "Mapped incident",
            Description: "Mapped desc",
            CrimeType: "Assault",
            Severity: "Medium",
            Latitude: 0,
            Longitude: 0);

        // Act
        var id = await _service.CreateAsync(command);
        var dto = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(dto);
        Assert.Equal("Mapped incident", dto.Title);
        Assert.Equal("Mapped desc", dto.Description);
        Assert.Equal("Assault", dto.CrimeType);
        Assert.Equal("Medium", dto.Severity);
        Assert.Null(dto.Latitude);
        Assert.Null(dto.Longitude);
    }

    #endregion

    #region BulkCreateAsync

    [Fact]
    public async Task BulkCreateAsync_WithMultipleIncidents_ReturnsCorrectCount()
    {
        // Arrange
        var incidents = new[]
        {
            new CreateIncidentCommand("Incident 1", "Desc 1", "Theft", "Low", 0, 0),
            new CreateIncidentCommand("Incident 2", "Desc 2", "Assault", "High", 0, 0),
            new CreateIncidentCommand("Incident 3", "Desc 3", "Vandalism", "Medium", 0, 0)
        };
        var command = new BulkCreateIncidentsCommand(incidents);

        // Act
        var result = await _service.BulkCreateAsync(command);

        // Assert
        Assert.Equal(3, result.CreatedCount);
        Assert.Equal(3, await _context.Incidents.LongCountAsync());
    }

    [Fact]
    public async Task BulkCreateAsync_WithEmptyList_ReturnsZero()
    {
        // Arrange
        var command = new BulkCreateIncidentsCommand(Array.Empty<CreateIncidentCommand>());

        // Act
        var result = await _service.BulkCreateAsync(command);

        // Assert
        Assert.Equal(0, result.CreatedCount);
    }

    #endregion

    #region GetPaginatedAsync

    [Fact]
    public async Task GetPaginatedAsync_WithNoSearch_ReturnsAllItems()
    {
        // Arrange — seed 5 incidents
        for (int i = 0; i < 5; i++)
        {
            await _service.CreateAsync(new CreateIncidentCommand(
                $"Incident {i}", null, "Theft", "Low", 0, 0));
        }

        // Act
        var result = await _service.GetPaginatedAsync(search: "", pageNumber: 1, pageSize: 10);

        // Assert
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(5, result.Items.Count());
    }

    [Fact]
    public async Task GetPaginatedAsync_WithSearch_ReturnsFilteredItems()
    {
        // Arrange
        await _service.CreateAsync(new CreateIncidentCommand("Fire incident", null, "Vandalism", "High", 0, 0));
        await _service.CreateAsync(new CreateIncidentCommand("Water leak", null, "Theft", "Low", 0, 0));

        // Act
        var result = await _service.GetPaginatedAsync(search: "Fire", pageNumber: 1, pageSize: 10);

        // Assert
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetPaginatedAsync_WithPagination_ReturnsCorrectPage()
    {
        // Arrange — seed 10 incidents
        for (int i = 0; i < 10; i++)
        {
            await _service.CreateAsync(new CreateIncidentCommand(
                $"Item {i}", null, "Theft", "Low", 0, 0));
        }

        // Act — page 2 with pageSize 3
        var result = await _service.GetPaginatedAsync(search: "", pageNumber: 2, pageSize: 3);

        // Assert
        Assert.Equal(10, result.TotalCount);
        Assert.Equal(3, result.PageSize);
        Assert.Equal(2, result.PageNumber);
        Assert.True(result.Items.Count() <= 3);
    }

    [Fact]
    public async Task GetPaginatedAsync_SearchCaseInsensitive_ReturnsMatches()
    {
        // Arrange
        await _service.CreateAsync(new CreateIncidentCommand("ALERT: Fire", null, "Vandalism", "High", 0, 0));

        // Act
        var result = await _service.GetPaginatedAsync(search: "alert", pageNumber: 1, pageSize: 10);

        // Assert
        Assert.Equal(1, result.TotalCount);
    }

    #endregion

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ReturnsDto()
    {
        // Arrange
        var command = new CreateIncidentCommand("Find me", "desc", "Theft", "Low", 0, 0);
        var id = await _service.CreateAsync(command);

        // Act
        var result = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Find me", result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ReturnsNull()
    {
        // Act
        var result = await _service.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region GetEnumsAsync

    [Fact]
    public async Task GetEnumsAsync_ReturnsCrimeTypesAndSeverities()
    {
        // Act
        var result = await _service.GetEnumsAsync(null);

        // Assert
        Assert.NotNull(result);
        // Result is an anonymous object with CrimeTypes and Severities arrays
        var crimeTypes = result.GetType().GetProperty("CrimeTypes")?.GetValue(result) as string[];
        var severities = result.GetType().GetProperty("Severities")?.GetValue(result) as string[];

        Assert.NotNull(crimeTypes);
        Assert.NotNull(severities);
        Assert.Contains("Theft", crimeTypes);
        Assert.Contains("Assault", crimeTypes);
        Assert.Contains("Low", severities);
        Assert.Contains("Critical", severities);
    }

    #endregion

    #region ML Placeholder Methods

    [Fact]
    public async Task GenerateClustersAsync_ReturnsPlaceholderResponse()
    {
        // Act
        var result = await _service.GenerateClustersAsync();

        // Assert
        Assert.NotNull(result);
        var message = result.GetType().GetProperty("message")?.GetValue(result)?.ToString();
        Assert.Contains("placeholder", message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GenerateGroupedClustersAsync_ReturnsPlaceholderResponse()
    {
        // Act
        var result = await _service.GenerateGroupedClustersAsync();

        // Assert
        Assert.NotNull(result);
        var message = result.GetType().GetProperty("message")?.GetValue(result)?.ToString();
        Assert.Contains("placeholder", message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GenerateStatisticalForecastAsync_ReturnsPlaceholderResponse()
    {
        // Act
        var request = new StatisticalForecastRequest(
            ClusterData: null, horizon: 12, confidenceLevel: 0.95,
            ModelType: "Linear", includeSeasonality: true, weightRecentData: false,
            includeTimeOfDay: false, includeMonthOfYear: false, includeTrend: true,
            CrimeTypeFilter: null, SeverityFilter: null, customThresholds: null, riskScoringConfig: null);
        var result = await _service.GenerateStatisticalForecastAsync(request);

        // Assert
        Assert.NotNull(result);
        var message = result.GetType().GetProperty("message")?.GetValue(result)?.ToString();
        Assert.Contains("placeholder", message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ValidateForecastModelAsync_ReturnsValidationResult()
    {
        // Arrange
        var request = new ValidateForecastModelCommand(
            ClusterData: null, horizon: 12, confidenceLevel: 0.95,
            ModelType: "Linear", includeSeasonality: true, weightRecentData: false,
            includeTimeOfDay: false, includeMonthOfYear: false, includeTrend: true,
            CrimeTypeFilter: null, SeverityFilter: null);

        // Act
        var result = await _service.ValidateForecastModelAsync(request);

        // Assert
        Assert.NotNull(result);
        var accuracy = result.GetType().GetProperty("validation")?
            .GetValue(result)?
            .GetType()
            .GetProperty("accuracy")?.GetValue(result.GetType().GetProperty("validation")?.GetValue(result)) as double?;
        Assert.NotNull(accuracy);
    }

    [Fact]
    public async Task AssessDataQualityAsync_ReturnsQualityScores()
    {
        // Arrange
        var clusterData = new[] { new ClusterGroup("1", new[] { new ClusterPoint(0, 0) }) };

        // Act
        var result = await _service.AssessDataQualityAsync(clusterData);

        // Assert
        Assert.NotNull(result);
        var completeness = result.GetType().GetProperty("completeness")?.GetValue(result) as int?;
        Assert.Equal(100, completeness);
    }

    [Fact]
    public async Task PredictHotspotsAsync_ReturnsPlaceholderResponse()
    {
        // Arrange
        var command = new PredictHotspotsCommand(
            ClusterData: Array.Empty<ClusterGroup>(), horizon: 12);

        // Act
        var result = await _service.PredictHotspotsAsync(command);

        // Assert
        Assert.NotNull(result);
        var message = result.GetType().GetProperty("message")?.GetValue(result)?.ToString();
        Assert.Contains("placeholder", message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DetectAnomaliesAsync_ReturnsPlaceholderResponse()
    {
        // Arrange
        var command = new DetectAnomaliesCommand(
            ClusterData: Array.Empty<ClusterGroup>(), threshold: 2.0);

        // Act
        var result = await _service.DetectAnomaliesAsync(command);

        // Assert
        Assert.NotNull(result);
        var message = result.GetType().GetProperty("message")?.GetValue(result)?.ToString();
        Assert.Contains("placeholder", message, StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region ClearAsync

    [Fact]
    public async Task ClearAsync_RemovesAllIncidents()
    {
        // Arrange
        await _service.CreateAsync(new CreateIncidentCommand("Keep me", null, "Theft", "Low", 0, 0));
        await _service.CreateAsync(new CreateIncidentCommand("Also keep", null, "Assault", "High", 0, 0));

        // Act
        await _service.ClearAsync();

        // Assert
        Assert.Equal(0, await _context.Incidents.LongCountAsync());
    }

    #endregion
}
