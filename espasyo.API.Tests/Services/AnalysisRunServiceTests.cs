using System;
using System.Linq;
using System.Threading.Tasks;
using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class AnalysisRunServiceTests
{
    private static ApplicationDbContext _context = TestDbContextFactory.Create();
    private readonly AnalysisRunService _service = new(_context);

    private static CreateAnalysisRunRequest CreateRequest() => new(
        "{ \"parameters\": 1 }",
        "{ \"clusters\": [] }",
        "{ \"quality\": true }"
    );

    [Fact]
    public async Task CreateAsync_StoresRunWithProvidedJson()
    {
        // Arrange
        var request = CreateRequest();

        // Act
        var run = await _service.CreateAsync(request);

        // Assert
        Assert.Equal("{ \"parameters\": 1 }", run.ParametersJson);
        Assert.Equal("{ \"clusters\": [] }", run.ClusterGroupsJson);
        Assert.Equal("{ \"quality\": true }", run.QualityMetricsJson);
    }

    [Fact]
    public async Task CreateAsync_GeneratesNonEmptyId()
    {
        // Act
        var run = await _service.CreateAsync(CreateRequest());

        // Assert
        Assert.NotEqual(Guid.Empty, run.Id);
    }

    [Fact]
    public async Task CreateAsync_DefaultsUserIdToSystem()
    {
        // Act
        var run = await _service.CreateAsync(CreateRequest());

        // Assert
        Assert.Equal("system", run.CreatedBy);
    }

    [Fact]
    public async Task CreateAsync_WithCustomUserId_StoresUserId()
    {
        // Act
        var run = await _service.CreateAsync(CreateRequest(), "user-42");

        // Assert
        Assert.Equal("user-42", run.CreatedBy);
    }

    [Fact]
    public async Task GetAllAsync_IncludesCreatedRuns()
    {
        // Act
        var created = await _service.CreateAsync(CreateRequest());
        var (total, items) = await _service.GetAllAsync();

        // Assert
        Assert.Contains(items!, i => i.Id == created.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCreatedRun()
    {
        // Act
        var created = await _service.CreateAsync(CreateRequest());
        var result = await _service.GetByIdAsync(created.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(created.Id, result!.Id);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        // Act
        var result = await _service.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_KnownId_ReturnsTrue()
    {
        // Act
        var created = await _service.CreateAsync(CreateRequest());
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
    public async Task GetAllAsync_ReturnsPageItemsWithinPageSize()
    {
        // Arrange: seed 5 runs
        for (var i = 0; i < 5; i++)
        {
            await _service.CreateAsync(CreateRequest());
        }

        // Act
        var (total, items) = await _service.GetAllAsync(1, 3);

        // Assert - pagination respects the requested page size regardless of prior state
        Assert.True(total >= 5, $"expected at least 5 total runs, got {total}");
        Assert.NotNull(items);
        Assert.Equal(3, items!.Count());
    }
}
