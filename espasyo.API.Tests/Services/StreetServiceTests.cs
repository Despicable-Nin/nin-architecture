using System;
using System.Linq;
using System.Threading.Tasks;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class StreetServiceTests
{
    private readonly StreetService _service = new();
    private readonly CreateStreetCommand _command = new("Main Street", "ALB");

    [Fact]
    public async Task CreateAsync_ReturnsStreetWithAssignedId()
    {
        // Act
        var dto = await _service.CreateAsync(_command);

        // Assert - id is a real, non-empty guid
        Assert.NotEqual(Guid.Empty, dto.Id);
    }

    [Fact]
    public async Task CreateAsync_StoresTheCommandName()
    {
        // Act
        var dto = await _service.CreateAsync(_command);

        // Assert
        Assert.Equal("Main Street", dto.Name);
    }

    [Fact]
    public async Task CreateAsync_StoresTheCommandPrecinctCode()
    {
        // Act
        var dto = await _service.CreateAsync(_command);

        // Assert
        Assert.Equal("ALB", dto.PrecinctCode);
    }

    [Fact]
    public async Task CreateAsync_SetsCreatedAtToUtcNow()
    {
        // Act
        var before = DateTime.UtcNow;
        var dto = await _service.CreateAsync(_command);
        var after = DateTime.UtcNow;

        // Assert - creation timestamp is roughly now, not a default zero date
        Assert.True(dto.CreatedAt >= before.AddSeconds(-5) && dto.CreatedAt <= after.AddSeconds(5),
            $"CreatedAt was {dto.CreatedAt}");
    }

    [Fact]
    public async Task CreateAsync_MakesStreetQueryableViaGetAllAsync()
    {
        // Act
        var created = await _service.CreateAsync(_command);
        var all = await _service.GetAllAsync();

        // Assert - the created street is present in the collection
        Assert.Contains(all, s => s.Id == created.Id);
    }

    [Fact]
    public async Task CreateAsync_GeneratesUniqueIds()
    {
        // Act
        var first = await _service.CreateAsync(new CreateStreetCommand("A", "ALB"));
        var second = await _service.CreateAsync(new CreateStreetCommand("B", "AAL"));

        // Assert
        Assert.NotEqual(first.Id, second.Id);
    }
}
