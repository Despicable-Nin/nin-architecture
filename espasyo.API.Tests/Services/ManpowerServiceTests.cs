using System.Globalization;
using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;

namespace espasyo.API.Tests.Services;

public class ManpowerServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistAndReturnId()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ManpowerService(context);
        var command = new CreateManpowerCommand(
            PrecinctId: Guid.NewGuid(),
            PrecinctName: "Precinct A",
            HeadCount: 10,
            Shift: 0,
            Status: "Active");

        // Act
        var id = await service.CreateAsync(command);

        // Assert
        Assert.NotEqual(Guid.Empty, id);
        TestDbContextFactory.Destroy(context);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowOnDuplicatePrecinctShift()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ManpowerService(context);
        var command = new CreateManpowerCommand(
            PrecinctId: Guid.NewGuid(),
            PrecinctName: "Precinct A",
            HeadCount: 10,
            Shift: 0,
            Status: "Active");
        await service.CreateAsync(command);

        // Act
        var duplicate = new CreateManpowerCommand(
            PrecinctId: command.PrecinctId,
            PrecinctName: "Precinct A",
            HeadCount: 15,
            Shift: 0,
            Status: "Active");
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(duplicate));

        // Assert
        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyWhenNoData()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ManpowerService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnSeededData()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        await SeedManpower(context, 3);
        var service = new ManpowerService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Equal(3, result.Length);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnEntity()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var id = (await SeedManpower(context, 1)).First().Id;
        var service = new ManpowerService(context);

        // Act
        var result = await service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNullWhenNotFound()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ManpowerService(context);

        // Act
        var result = await service.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpsertAsync_ShouldUpdateExisting()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var entity = await SeedManpower(context, 1);
        var service = new ManpowerService(context);
        var command = new CreateManpowerCommand(
            PrecinctId: entity[0].PrecinctId,
            PrecinctName: "Updated",
            HeadCount: 20,
            Shift: entity[0].Shift,
            Status: "Active");

        // Act
        var result = await service.UpsertAsync(command);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task UpsertAsync_ShouldCreateWhenNotExists()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ManpowerService(context);
        var command = new CreateManpowerCommand(
            PrecinctId: Guid.NewGuid(),
            PrecinctName: "New Precinct",
            HeadCount: 10,
            Shift: 1,
            Status: "Active");

        // Act
        var result = await service.UpsertAsync(command);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnTrueAndUpdate()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var entity = await SeedManpower(context, 1);
        var service = new ManpowerService(context);
        var command = new UpdateManpowerCommand(
            Id: entity[0].Id, HeadCount: 25);

        // Act
        var result = await service.UpdateAsync(entity[0].Id, command);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalseWhenNotFound()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ManpowerService(context);
        var command = new UpdateManpowerCommand(
            Id: Guid.NewGuid(), HeadCount: 10);

        // Act
        var result = await service.UpdateAsync(Guid.NewGuid(), command);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetByPrecinctAsync_ShouldReturnMatchingEntities()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var precinctId = Guid.NewGuid();
        await SeedManpowerByPrecinct(context, precinctId, 3);
        var service = new ManpowerService(context);

        // Act
        var result = await service.GetByPrecinctAsync(precinctId);

        // Assert
        Assert.Equal(3, result.Count());
    }

    [Fact]
    public async Task GetSummaryAsync_ShouldReturnValidSummary()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        await SeedManpower(context, 4);
        var service = new ManpowerService(context);

        // Act
        var result = await service.GetSummaryAsync(2026);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task AnalyzeManpowerAsync_ShouldReturnRecommendations()
    {
        // Arrange
        var service = new ManpowerService(null!);
        var request = new ManpowerAnalysisRequest(
            Year: 2026,
            PredictedCaseCounts: new Dictionary<Guid, int>
            {
                { Guid.NewGuid(), 25 },
                { Guid.NewGuid(), 40 }
            });

        // Act
        var result = await service.AnalyzeManpowerAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Recommendations.Count);
    }

    [Fact]
    public async Task CalculateDynamicAllocationAsync_ShouldReturnRecommendations()
    {
        // Arrange
        var service = new ManpowerService(null!);
        var request = new DynamicAllocationRequest(new List<ForecastData>
        {
            new(Guid.NewGuid(), 30),
            new(Guid.NewGuid(), 15)
        });

        // Act
        var result = await service.CalculateDynamicAllocationAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Recommendations.Count);
    }

    [Fact]
    public async Task GetAvailableShifts_ShouldReturnThreeShifts()
    {
        // Arrange
        var service = new ManpowerService(null!);

        // Act
        var result = await service.GetAvailableShiftsAsync();

        // Assert
        Assert.Equal(3, result.Length);
    }

    [Fact]
    public async Task GetPrecinctsAsync_ShouldReturnEmptyWhenNoData()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ManpowerService(context);

        // Act
        var result = await service.GetPrecinctsAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task UpsertPrecinctsAsync_ShouldCreateWhenNew()
    {
        // Arrange
        var context = TestDbContextFactory.Create();
        var service = new ManpowerService(context);
        var request = new UpsertPrecinctsRequest(new List<PrecinctData>
        {
            new("Precinct A", "P001", 5000, 10.5m, 14.5m, 121.0m, null, null)
        });

        // Act
        var (total, created, updated) = await service.UpsertPrecinctsAsync(request);

        // Assert
        Assert.Equal(1, total);
        Assert.Equal(1, created);
        Assert.Equal(0, updated);
    }

    private static async Task<(Guid Id, Guid PrecinctId)> SeedManpowerAndGetId(ApplicationDbContext context)
    {
        var entity = new Entities.Manpower(Guid.NewGuid(), 0, 10);
        context.Manpowers.Add(entity);
        await context.SaveChangesAsync();
        return (entity.Id, entity.PrecinctId);
    }

    private static async Task<List<(Guid Id, Guid PrecinctId, int Shift)>> SeedManpower(ApplicationDbContext context, int count)
    {
        var results = new List<(Guid Id, Guid PrecinctId, int Shift)>();
        for (var i = 0; i < count; i++)
        {
            var entity = new Entities.Manpower(Guid.NewGuid(), i, 10);
            context.Manpowers.Add(entity);
            await context.SaveChangesAsync();
            results.Add((entity.Id, entity.PrecinctId, entity.Shift));
        }
        return results;
    }

    private static async Task SeedManpowerByPrecinct(ApplicationDbContext context, Guid precinctId, int count)
    {
        for (var i = 0; i < count; i++)
        {
            context.Manpowers.Add(new Entities.Manpower(precinctId, i, 10));
        }
        await context.SaveChangesAsync();
    }
}
