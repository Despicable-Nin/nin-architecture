using espasyo.API.Models;
using espasyo.API.Services;

namespace espasyo.API.Tests.Services;

public class ForecastRunServiceTests : IDisposable
{
    private ApplicationDbContext _context = null!;
    private ForecastRunService _service = null!;

    public ForecastRunServiceTests()
    {
        _context = TestDbContextFactory.Create();
        _service = new ForecastRunService(_context);
    }

    public void Dispose()
    {
        TestDbContextFactory.Destroy(_context);
        GC.SuppressFinalize(this);
    }

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_WithValidCommand_ReturnsDto()
    {
        // Arrange
        var command = new SaveForecastRunCommand("Test forecast", "{}");

        // Act
        var result = await _service.CreateAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test forecast", result.Name);
        Assert.Equal(6, result.Horizon);
        Assert.Equal(0.95, result.ConfidenceLevel);
        Assert.Equal("Linear", result.ModelType);
        Assert.Equal("system", result.GeneratedById);

        // Verify persisted
        var entity = await _context.ForecastRuns.FindAsync(result.Id);
        Assert.NotNull(entity);
    }

    [Fact]
    public async Task CreateAsync_WithNullName_ReturnsEmptyName()
    {
        // Arrange
        var command = new SaveForecastRunCommand(null, "{}");

        // Act
        var result = await _service.CreateAsync(command);

        // Assert
        Assert.Equal(string.Empty, result.Name);
    }

    #endregion

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_WithNoItems_ReturnsEmpty()
    {
        // Act
        var (total, items) = await _service.GetAllAsync(1, 20);

        // Assert
        Assert.Equal(0, total);
        Assert.Empty(items);
    }

    [Fact]
    public async Task GetAllAsync_WithItems_ReturnsAll()
    {
        // Arrange
        await _service.CreateAsync(new SaveForecastRunCommand("Forecast A", "{}"));
        await _service.CreateAsync(new SaveForecastRunCommand("Forecast B", "{}"));
        await _service.CreateAsync(new SaveForecastRunCommand("Forecast C", "{}"));

        // Act
        var (total, items) = await _service.GetAllAsync(1, 20);

        // Assert
        Assert.Equal(3, total);
        Assert.Equal(3, items.Count());
    }

    [Fact]
    public async Task GetAllAsync_WithPagination_ReturnsCorrectPage()
    {
        // Arrange — seed 5 forecasts
        for (int i = 0; i < 5; i++)
            await _service.CreateAsync(new SaveForecastRunCommand($"F{i}", "{}"));

        // Act — page 1, pageSize 2
        var (total, items) = await _service.GetAllAsync(1, 2);

        // Assert
        Assert.Equal(5, total);
        Assert.Equal(2, items.Count());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOrderedByRunAtDescending()
    {
        // Arrange
        await _service.CreateAsync(new SaveForecastRunCommand("Old", "{}"));
        await Task.Delay(10);
        await _service.CreateAsync(new SaveForecastRunCommand("New", "{}"));

        // Act
        var (_, items) = await _service.GetAllAsync(1, 20);
        var itemNames = items.Select(i => i.Name).ToList();

        // Assert — newest first
        Assert.Equal("New", itemNames[0]);
    }

    #endregion

    #region DeleteAsync

    [Fact]
    public async Task DeleteAsync_WithExistingId_ReturnsTrue()
    {
        // Arrange
        var dto = await _service.CreateAsync(new SaveForecastRunCommand("Delete me", "{}"));

        // Act
        var result = await _service.DeleteAsync(dto.Id);

        // Assert
        Assert.True(result);
        Assert.Null(await _context.ForecastRuns.FindAsync(dto.Id));
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentId_ReturnsFalse()
    {
        // Act
        var result = await _service.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }

    #endregion

    #region GetResultsAsync

    [Fact]
    public async Task GetResultsAsync_WithNoResults_ReturnsEmptyList()
    {
        // Arrange
        var dto = await _service.CreateAsync(new SaveForecastRunCommand("Empty", "{}"));

        // Act
        var results = await _service.GetResultsAsync(dto.Id);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task GetResultsAsync_WithNonExistentId_ReturnsEmptyList()
    {
        // Act
        var results = await _service.GetResultsAsync(Guid.NewGuid());

        // Assert
        Assert.Empty(results);
    }

    #endregion

    #region GetSpatialDataAsync

    [Fact]
    public async Task GetSpatialDataAsync_WithNonExistentId_ReturnsEmptyData()
    {
        // Act
        var result = await _service.GetSpatialDataAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
        var dataProp = result.GetType().GetProperty("data");
        Assert.NotNull(dataProp);
    }

    [Fact]
    public async Task GetSpatialDataAsync_ReturnsMessage()
    {
        // Arrange
        var dto = await _service.CreateAsync(new SaveForecastRunCommand("Spatial", "{}"));

        // Act
        var result = await _service.GetSpatialDataAsync(dto.Id);

        // Assert
        var message = result.GetType().GetProperty("message")?.GetValue(result)?.ToString();
        Assert.Equal("Spatial data retrieved", message);
    }

    #endregion

    #region GetTimeOfDayDataAsync

    [Fact]
    public async Task GetTimeOfDayDataAsync_WithNonExistentId_ThrowsKeyNotFound()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.GetTimeOfDayDataAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetTimeOfDayDataAsync_WithExistingId_ReturnsPlaceholder()
    {
        // Arrange
        var dto = await _service.CreateAsync(new SaveForecastRunCommand("TOD", "{}"));

        // Act
        var result = await _service.GetTimeOfDayDataAsync(dto.Id);

        // Assert
        var message = result.GetType().GetProperty("message")?.GetValue(result)?.ToString();
        Assert.Contains("placeholder", message, StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region GetRiskPeriodsAsync

    [Fact]
    public async Task GetRiskPeriodsAsync_WithNoResults_ReturnsEmptyList()
    {
        // Arrange
        var dto = await _service.CreateAsync(new SaveForecastRunCommand("Risks", "{}"));

        // Act
        var results = await _service.GetRiskPeriodsAsync(dto.Id);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task GetRiskPeriodsAsync_WithNonExistentId_ReturnsEmptyList()
    {
        // Act
        var results = await _service.GetRiskPeriodsAsync(Guid.NewGuid());

        // Assert
        Assert.Empty(results);
    }

    #endregion

    #region GetHistoricalDataAsync

    [Fact]
    public async Task GetHistoricalDataAsync_WithNonExistentId_ThrowsKeyNotFound()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.GetHistoricalDataAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetHistoricalDataAsync_WithExistingId_ReturnsPlaceholder()
    {
        // Arrange
        var dto = await _service.CreateAsync(new SaveForecastRunCommand("Hist", "{}"));

        // Act
        var result = await _service.GetHistoricalDataAsync(dto.Id);

        // Assert
        var message = result.GetType().GetProperty("message")?.GetValue(result)?.ToString();
        Assert.Contains("placeholder", message, StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region EvaluateAsync

    [Fact]
    public async Task EvaluateAsync_WithNonExistentId_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.EvaluateAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task EvaluateAsync_WithExistingId_ReturnsEvaluationResult()
    {
        // Arrange
        var dto = await _service.CreateAsync(new SaveForecastRunCommand("Eval", "{}"));

        // Act
        var result = await _service.EvaluateAsync(dto.Id);

        // Assert
        Assert.NotNull(result);
        var accuracy = result.GetType().GetProperty("accuracy")?.GetValue(result) as double?;
        Assert.Equal(0.92, accuracy);
    }

    #endregion

    #region SaveSnapshotAsync

    [Fact]
    public async Task SaveSnapshotAsync_WithExistingId_ReturnsDto()
    {
        // Arrange
        var dto = await _service.CreateAsync(new SaveForecastRunCommand("Snapshot", "{}"));
        var command = new SaveForecastSnapshotCommand(dto.Id, "snapshot data");

        // Act
        var result = await _service.SaveSnapshotAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Id, result.Id);
    }

    [Fact]
    public async Task SaveSnapshotAsync_WithNonExistentId_ThrowsArgumentException()
    {
        // Arrange
        var command = new SaveForecastSnapshotCommand(Guid.NewGuid(), "snapshot data");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.SaveSnapshotAsync(command));
    }

    #endregion

    #region Clear

    [Fact]
    public async Task Clear_RemovesAllEntities()
    {
        // Arrange
        await _service.CreateAsync(new SaveForecastRunCommand("Clear me 1", "{}"));
        await _service.CreateAsync(new SaveForecastRunCommand("Clear me 2", "{}"));

        // Act
        _service.Clear();

        // Assert
        Assert.Equal(0, await _context.ForecastRuns.LongCountAsync());
        Assert.Equal(0, await _context.ForecastResults.LongCountAsync());
        Assert.Equal(0, await _context.SpatialForecastResults.LongCountAsync());
        Assert.Equal(0, await _context.SeasonalDecompositionResults.LongCountAsync());
    }

    #endregion
}
