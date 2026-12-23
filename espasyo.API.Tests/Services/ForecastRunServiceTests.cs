using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;

namespace espasyo.API.Tests.Services;

public class ForecastRunServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistAndReturnDto()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ForecastRunService(context);
        var command = new SaveForecastRunCommand(Name: "Test forecast", ParametersJson: "{}");

        // Act
        var result = await service.CreateAsync(command);

        // Assert
        Assert.NotNull(result.Id);
        Assert.Equal("Test forecast", result.Name);
        Assert.Equal(6, result.Horizon);
        Assert.Equal(0.95, result.ConfidenceLevel);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllWhenNoData()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ForecastRunService(context);

        // Act
        var (total, items) = await service.GetAllAsync(1, 20);

        // Assert
        Assert.Equal(0, total);
        Assert.Empty(items);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnSeededData()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        await SeedForecastRuns(context, 5);
        var service = new ForecastRunService(context);

        // Act
        var (total, items) = await service.GetAllAsync(1, 20);

        // Assert
        Assert.Equal(5, total);
        Assert.Equal(5, items.Count());
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveAndReturnTrue()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        await SeedForecastRuns(context, 3);
        var service = new ForecastRunService(context);
        var firstId = (await context.ForecastRuns.FirstAsync()).Id;

        // Act
        var result = await service.DeleteAsync(firstId);

        // Assert
        Assert.True(result);
        Assert.False(await context.ForecastRuns.AnyAsync(f => f.Id == firstId));
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalseWhenNotFound()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ForecastRunService(context);

        // Act
        var result = await service.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetResultsAsync_ShouldReturnEmptyWhenNoResults()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var runId = (await SeedForecastRuns(context, 1)).First().Id;
        var service = new ForecastRunService(context);

        // Act
        var result = await service.GetResultsAsync(runId);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetResultsAsync_ShouldReturnSeededResults()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var runId = (await SeedForecastRuns(context, 1)).First().Id;
        await context.ForecastResults.AddRangeAsync(
            new ForecastRun.ForecastResult { ForecastRunId = runId, CrimeType = "Theft", Month = 1, Year = 2026, PredictedValue = 100, LowerBound = 80, UpperBound = 120, Confidence = 0.95, RiskLevel = "High", Trend = "Up" },
            new ForecastRun.ForecastResult { ForecastRunId = runId, CrimeType = "Assault", Month = 2, Year = 2026, PredictedValue = 75, LowerBound = 60, UpperBound = 90, Confidence = 0.9, RiskLevel = "Medium", Trend = "Down" });
        await context.SaveChangesAsync();
        var service = new ForecastRunService(context);

        // Act
        var result = await service.GetResultsAsync(runId);

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetSpatialDataAsync_ShouldReturnDataWhenExist()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var runId = (await SeedForecastRuns(context, 1)).First().Id;
        await context.SpatialForecastResults.AddAsync(
            new ForecastRun.SpatialForecastResult { ForecastRunId = runId, PrecinctName = "Test", ClusterId = 1, Latitude = 14.5, Longitude = 121.0, Month = 1, Year = 2026, PredictedValue = 50, LowerBound = 40, UpperBound = 60, Confidence = 0.95, RiskLevel = "Medium", Trend = "Stable" });
        await context.SaveChangesAsync();
        var service = new ForecastRunService(context);

        // Act
        var result = await service.GetSpatialDataAsync(runId);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetTimeOfDayDataAsync_ShouldReturnPlaceholder()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var runId = (await SeedForecastRuns(context, 1)).First().Id;
        var service = new ForecastRunService(context);

        // Act
        var result = await service.GetTimeOfDayDataAsync(runId);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetRiskPeriodsAsync_ShouldReturnEmptyWhenNoResults()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var runId = (await SeedForecastRuns(context, 1)).First().Id;
        var service = new ForecastRunService(context);

        // Act
        var result = await service.GetRiskPeriodsAsync(runId);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetHistoricalDataAsync_ShouldReturnPlaceholder()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var runId = (await SeedForecastRuns(context, 1)).First().Id;
        var service = new ForecastRunService(context);

        // Act
        var result = await service.GetHistoricalDataAsync(runId);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task EvaluateAsync_ShouldReturnEvaluationResult()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var runId = (await SeedForecastRuns(context, 1)).First().Id;
        var service = new ForecastRunService(context);

        // Act
        var result = await service.EvaluateAsync(runId);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task SaveSnapshotAsync_ShouldReturnDtoWhenExists()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var runId = (await SeedForecastRuns(context, 1)).First().Id;
        var service = new ForecastRunService(context);

        // Act
        var result = await service.SaveSnapshotAsync(new SaveForecastSnapshotCommand(runId, "{}"));

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task EvaluateAsync_ShouldThrowWhenNotFound()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ForecastRunService(context);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(async () => await service.EvaluateAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task SaveSnapshotAsync_ShouldThrowWhenNotFound()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ForecastRunService(context);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(async () => await service.SaveSnapshotAsync(new SaveForecastSnapshotCommand(Guid.NewGuid(), "{}")));
    }
}
