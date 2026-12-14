using System;
using System.Linq;
using System.Threading.Tasks;
using espasyo.API.Models;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class ForecastRunServiceTests
{
    private readonly ForecastRunService _service = new();
    private static int _counter;

    private static string NewId() => $"run-{Interlocked.Increment(ref _counter)}";

    [Fact]
    public async Task CreateAsync_ReturnsRunWithProvidedName()
    {
        // Arrange
        var command = new SaveForecastRunCommand("Q1 Forecast", "{}");

        // Act
        var run = await _service.CreateAsync(command);

        // Assert
        Assert.Equal("Q1 Forecast", run.Name);
    }

    [Fact]
    public async Task CreateAsync_GeneratesNonEmptyId()
    {
        // Act
        var run = await _service.CreateAsync(new SaveForecastRunCommand(NewId(), "{}"));

        // Assert
        Assert.NotEqual(Guid.Empty, run.Id);
    }

    [Fact]
    public async Task CreateAsync_UniqueIdsPerRun()
    {
        // Act
        var a = await _service.CreateAsync(new SaveForecastRunCommand(NewId(), "{}"));
        var b = await _service.CreateAsync(new SaveForecastRunCommand(NewId(), "{}"));

        // Assert
        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsCreatedRuns()
    {
        // Act
        var created = await _service.CreateAsync(new SaveForecastRunCommand(NewId(), "{}"));
        var (total, items) = await _service.GetAllAsync(1, 10);

        // Assert
        Assert.Contains(items!, i => i.Id == created.Id);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPageItemsWithinPageSize()
    {
        // Arrange: seed 5 runs
        for (var i = 0; i < 5; i++)
        {
            await _service.CreateAsync(new SaveForecastRunCommand(NewId(), "{}"));
        }

        // Act
        var (total, items) = await _service.GetAllAsync(1, 3);

        // Assert - page size is respected regardless of prior state
        Assert.True(total >= 5, $"expected at least 5 total runs, got {total}");
        Assert.NotNull(items);
        Assert.Equal(3, items!.Count());
    }

    [Fact]
    public async Task DeleteAsync_KnownId_ReturnsTrue()
    {
        // Act
        var created = await _service.CreateAsync(new SaveForecastRunCommand(NewId(), "{}"));
        var deleted = await _service.DeleteAsync(created.Id);

        // Assert
        Assert.True(deleted);
    }

    [Fact]
    public async Task DeleteAsync_UnknownId_ReturnsFalse()
    {
        // Act
        var deleted = await _service.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.False(deleted);
    }

    [Fact]
    public async Task GetResultsAsync_UnknownId_ReturnsEmptyList()
    {
        // Act
        var results = await _service.GetResultsAsync(Guid.NewGuid());

        // Assert - results are keyed separately from runs, so unknown id yields empty
        Assert.NotNull(results);
        Assert.Empty(results);
    }

    [Fact]
    public async Task GetSpatialDataAsync_ReturnsPlaceholder()
    {
        // Act
        var result = await _service.GetSpatialDataAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task EvaluateAsync_ReturnsResults()
    {
        // Act
        var result = await _service.EvaluateAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetTimeOfDayDataAsync_UnknownId_ThrowsKeyNotFoundException()
    {
        // Act & Assert - time-of-day data requires a result entry keyed by run id
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetTimeOfDayDataAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetHistoricalDataAsync_UnknownId_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetHistoricalDataAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetRiskPeriodsAsync_UnknownId_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetRiskPeriodsAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task SaveSnapshotAsync_UnknownId_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SaveSnapshotAsync(new SaveForecastSnapshotCommand(Guid.NewGuid(), "data")));
    }
}
