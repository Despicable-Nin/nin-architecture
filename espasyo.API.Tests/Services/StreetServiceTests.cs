using Microsoft.EntityFrameworkCore;
using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class StreetServiceTests
{
    private ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid():N}")
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyResponseWhenNoStreets()
    {
        // Arrange
        var context = CreateContext();
        var service = new StreetService(context);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Streets);
    }

    [Fact]
    public async Task CreateAsync_ValidCommand_PersistsToDatabase()
    {
        // Arrange
        var context = CreateContext();
        // Seed a precinct so the street creation validation passes
        context.Precincts.Add(new Entities.Precinct("a1b2c3d4-e5f6-7890-abcd-ef1234567890", "Test Precinct"));
        await context.SaveChangesAsync();

        var service = new StreetService(context);
        var command = new CreateStreetCommand { Name = "Main Street", PrecinctId = "a1b2c3d4-e5f6-7890-abcd-ef1234567890" };

        // Act
        var result = await service.CreateAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, Guid.Parse(result.PrecinctId));

        // Verify it's in the database
        var all = await service.GetAllAsync();
        Assert.Single(all.Streets);
    }

    [Fact]
    public async Task CreateAsync_EmptyName_ThrowsArgumentException()
    {
        // Arrange
        var context = CreateContext();
        var service = new StreetService(context);
        var command = new CreateStreetCommand { Name = "", PrecinctId = "ALB" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(command));
    }

    [Fact]
    public async Task CreateAsync_InvalidPrecinctId_ThrowsArgumentException()
    {
        // Arrange
        var context = CreateContext();
        var service = new StreetService(context);
        var command = new CreateStreetCommand { Name = "Main St", PrecinctId = "not-a-guid" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(command));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedResultWithCorrectFields()
    {
        // Arrange
        var context = CreateContext();
        // Seed a precinct so the street creation validation passes
        context.Precincts.Add(new Entities.Precinct("b2c3d4e5-f6a7-8901-bcde-f12345678901", "Test Precinct"));
        await context.SaveChangesAsync();

        var service = new StreetService(context);
        var command = new CreateStreetCommand { Name = "Oak Avenue", PrecinctId = "b2c3d4e5-f6a7-8901-bcde-f12345678901" };

        await service.CreateAsync(command);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        var street = Assert.Single(result.Streets);
        Assert.Equal("Oak Avenue", street.Street);
        Assert.Equal("b2c3d4e5-f6a7-8901-bcde-f12345678901", street.PrecinctId);
        Assert.Equal("Test Precinct", street.PrecinctName);
    }
}
