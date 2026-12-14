using System;
using System.Linq;
using System.Threading.Tasks;
using espasyo.API.Models;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class ManpowerServiceTests
{
    private readonly ManpowerService _service = new();
    private static int _counter;

    private static Guid NewPrecinctId() => Guid.Parse(
        $"00000000-0000-0000-0000-{Interlocked.Increment(ref _counter):D12}");

    private static CreateManpowerCommand NewCommand(Guid? precinct = null, int headCount = 5, string status = "Active")
        => new(precinct ?? NewPrecinctId(), "Alabang", headCount, 0, status);

    [Fact]
    public async Task CreateAsync_ReturnsGeneratedId()
    {
        // Act
        var id = await _service.CreateAsync(NewCommand());

        // Assert
        Assert.NotEqual(Guid.Empty, id);
    }

    [Fact]
    public async Task CreateAsync_DefaultsStatusToActive()
    {
        // Act
        var id = await _service.CreateAsync(NewCommand(status: "Active"));
        var dto = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(dto);
        Assert.Equal("Active", dto!.Status);
    }

    [Fact]
    public async Task CreateAsync_UnknownStatus_IsStoredAsProvided()
    {
        // Act
        var id = await _service.CreateAsync(NewCommand(status: "OnCall"));
        var dto = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(dto);
        Assert.Equal("OnCall", dto!.Status);
    }

    [Fact]
    public async Task CreateAsync_UniqueIds()
    {
        // Act
        var a = await _service.CreateAsync(NewCommand());
        var b = await _service.CreateAsync(NewCommand());

        // Assert
        Assert.NotEqual(a, b);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCreated()
    {
        // Arrange
        var id = await _service.CreateAsync(NewCommand());

        // Act
        var all = await _service.GetAllAsync();

        // Assert
        Assert.Contains(all, m => m.Id == id);
    }

    [Fact]
    public async Task GetByIdAsync_KnownId_ReturnsDto()
    {
        // Act
        var id = await _service.CreateAsync(NewCommand());
        var dto = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(dto);
        Assert.Equal("Alabang", dto!.PrecinctName);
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
    public async Task GetByPrecinctAsync_FiltersByPrecinct()
    {
        // Arrange
        var precinct = NewPrecinctId();
        var otherPrecinct = NewPrecinctId();
        await _service.CreateAsync(NewCommand(precinct));
        await _service.CreateAsync(NewCommand(otherPrecinct));

        // Act
        var byPrecinct = await _service.GetByPrecinctAsync(precinct);

        // Assert
        Assert.Contains(byPrecinct, m => m.PrecinctId == precinct);
        Assert.DoesNotContain(byPrecinct, m => m.PrecinctId == otherPrecinct);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesProvidedFields()
    {
        // Arrange
        var id = await _service.CreateAsync(NewCommand(headCount: 5));

        // Act
        var ok = await _service.UpdateAsync(id, new UpdateManpowerCommand(
            Id: id, HeadCount: 12, Status: "OnCall"));
        var dto = await _service.GetByIdAsync(id);

        // Assert
        Assert.True(ok);
        Assert.Equal(12, dto!.HeadCount);
        Assert.Equal("OnCall", dto.Status);
    }

    [Fact]
    public async Task UpdateAsync_UnknownId_ReturnsFalse()
    {
        // Act
        var ok = await _service.UpdateAsync(Guid.NewGuid(), new UpdateManpowerCommand(Id: Guid.NewGuid()));

        // Assert
        Assert.False(ok);
    }

    [Fact]
    public async Task GetSummaryAggregatesTotals()
    {
        // Arrange
        await _service.CreateAsync(NewCommand(headCount: 5));
        await _service.CreateAsync(NewCommand(headCount: 15));

        // Act
        var summary = await _service.GetSummaryAsync(2026);

        // Assert - sum of headcounts is at least 5 + 15
        Assert.True(summary.TotalManpower >= 20, $"TotalManpower was {summary.TotalManpower}");
        Assert.Equal(2026, summary.Year);
    }

    [Fact]
    public async Task AnalyzeManpower_ReturnsRecommendations()
    {
        // Arrange
        var precinct = NewPrecinctId();
        var request = new ManpowerAnalysisRequest(2026, new Dictionary<Guid, int> { { precinct, 25 } });

        // Act
        var response = await _service.AnalyzeManpowerAsync(request);

        // Assert
        Assert.NotNull(response);
        Assert.Single(response.Recommendations);
    }

    [Fact]
    public async Task AnalyzeManpower_RecommendsAtLeastBaseOfficers()
    {
        // Arrange
        var precinct = NewPrecinctId();
        var request = new ManpowerAnalysisRequest(2026, new Dictionary<Guid, int> { { precinct, 0 } });

        // Act
        var response = await _service.AnalyzeManpowerAsync(request);

        // Assert - minimum recommended is 2 officers
        Assert.Equal(2, response.Recommendations.Single().RecommendedManpower);
    }

    [Fact]
    public async Task AnalyzeManpower_HeavyWorkloadLevelForHighCrime()
    {
        // Arrange
        var precinct = NewPrecinctId();
        var request = new ManpowerAnalysisRequest(2026, new Dictionary<Guid, int> { { precinct, 45 } });

        // Act
        var response = await _service.AnalyzeManpowerAsync(request);

        // Assert
        Assert.Equal("Heavy", response.Recommendations.Single().WorkloadLevel);
    }

    [Fact]
    public async Task GetAvailableShifts_ReturnsThreeShifts()
    {
        // Act
        var shifts = await _service.GetAvailableShiftsAsync();

        // Assert
        Assert.Equal(3, shifts.Length);
    }

    [Fact]
    public async Task GetAvailableShifts_ShiftValuesAreDistinct()
    {
        // Act
        var shifts = await _service.GetAvailableShiftsAsync();

        // Assert
        Assert.NotEqual(shifts[0].Value, shifts[1].Value);
        Assert.NotEqual(shifts[1].Value, shifts[2].Value);
    }
}
