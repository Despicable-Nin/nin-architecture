using System;
using System.Linq;
using System.Threading.Tasks;
using espasyo.API.Models;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class IncidentServiceTests
{
    private readonly IncidentService _service = new();

    private const string TestTitle = "Car Theft";
    private const string TestDescription = "Stolen from mall parking";
    private const string TestCrime = "Theft";
    private const string TestSeverity = "Medium";

    private static CreateIncidentCommand NewCommand(string title = TestTitle)
        => new(title, TestDescription, TestCrime, TestSeverity, 14.5, 121.2);

    [Fact]
    public async Task CreateAsync_ReturnsNonEmptyId()
    {
        // Act
        var id = await _service.CreateAsync(NewCommand());

        // Assert
        Assert.NotEqual(Guid.Empty, id);
    }

    [Fact]
    public async Task CreateAsync_StoresIncident()
    {
        // Act
        var id = await _service.CreateAsync(NewCommand());
        var dto = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(dto);
        Assert.Equal(TestTitle, dto!.Title);
        Assert.Equal(TestCrime, dto.CrimeType);
    }

    [Fact]
    public async Task CreateAsync_UniqueIds()
    {
        // Act
        var a = await _service.CreateAsync(NewCommand("Alpha"));
        var b = await _service.CreateAsync(NewCommand("Beta"));

        // Assert
        Assert.NotEqual(a, b);
    }

    [Fact]
    public async Task BulkCreateAsync_ReturnsCreatedCount()
    {
        // Arrange
        var commands = Enumerable.Range(0, 3).Select(_ => NewCommand()).ToList();

        // Act
        var result = await _service.BulkCreateAsync(new BulkCreateIncidentsCommand(commands));

        // Assert
        Assert.Equal(3, result.CreatedCount);
    }

    [Fact]
    public async Task GetPaginatedAsync_ReturnsItems()
    {
        // Arrange
        await _service.CreateAsync(NewCommand());

        // Act
        var page = await _service.GetPaginatedAsync("", 1, 10);

        // Assert
        Assert.NotNull(page.Items);
        Assert.True(page.TotalCount >= 1);
    }

    [Fact]
    public async Task GetPaginatedAsync_SearchFiltersByTitle()
    {
        // Arrange
        await _service.CreateAsync(NewCommand("Theft Report"));
        await _service.CreateAsync(NewCommand("Assault Report"));

        // Act
        var result = await _service.GetPaginatedAsync("theft", 1, 10);

        // Assert
        Assert.Contains(result.Items!, i => i.Title == "Theft Report");
        Assert.DoesNotContain(result.Items!, i => i.Title == "Assault Report");
    }

    [Fact]
    public async Task GetByIdAsync_KnownId_ReturnsDto()
    {
        // Act
        var id = await _service.CreateAsync(NewCommand());
        var dto = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(dto);
        Assert.Equal(TestSeverity, dto!.Severity);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        // Act
        var dto = await _service.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(dto);
    }

    [Fact]
    public async Task ClearAsync_ClearsIncidents()
    {
        // Arrange
        await _service.CreateAsync(NewCommand());

        // Act
        await _service.ClearAsync();
        var page = await _service.GetPaginatedAsync("", 1, 10);

        // Assert
        Assert.Equal(0, page.TotalCount);
    }

    [Fact]
    public async Task GetEnumsAsync_ReturnsCrimeTypes()
    {
        // Act
        var result = await _service.GetEnumsAsync("");

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GenerateClustersAsync_ReturnsResult()
    {
        // Act
        var result = await _service.GenerateClustersAsync();

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task ValidateForecastModelAsync_ReturnsValidation()
    {
        // Act
        var result = await _service.ValidateForecastModelAsync(new ValidateForecastModelCommand(
            null, 12, 0.95, "Linear", false, false, false, false, false, null, null));

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task PredictHotspotsAsync_ReturnsResult()
    {
        // Act
        var result = await _service.PredictHotspotsAsync(new PredictHotspotsCommand(Array.Empty<ClusterGroup>(), 12));

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task DetectAnomaliesAsync_ReturnsResult()
    {
        // Act
        var result = await _service.DetectAnomaliesAsync(new DetectAnomaliesCommand(Array.Empty<ClusterGroup>(), 3.0));

        // Assert
        Assert.NotNull(result);
    }
}
