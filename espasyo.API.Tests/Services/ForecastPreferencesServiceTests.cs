using System;
using System.Threading.Tasks;
using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class ForecastPreferencesServiceTests
{
    private static ApplicationDbContext _context = TestDbContextFactory.Create();
    private readonly ForecastPreferencesService _service = new(_context);
    private static int _next = 0;

    private string NewUserId() => $"user-{Interlocked.Increment(ref _next)}";

    private static UpdatePreferencesRequest UpdateRequest() => new()
    {
        DefaultHorizon = 12,
        DefaultConfidenceLevel = 0.8,
        DefaultModelType = "ARIMA",
        ShowEnsembleView = false,
        ShowHotspotTimeline = false,
        EnabledTimeAnimation = true,
        PreferredTopN = 25,
        PreferredPrecincts = "ALB,TUN",
        PreferredCrimeTypes = "Theft,Burglary"
    };

    [Fact]
    public async Task GetAsync_UnknownUser_ReturnsDefaultHorizonSix()
    {
        // Act
        var prefs = await _service.GetAsync(NewUserId());

        // Assert
        Assert.NotNull(prefs);
        Assert.Equal(6, prefs.DefaultHorizon);
    }

    [Fact]
    public async Task GetAsync_UnknownUser_ReturnsDefaultConfidenceLevel()
    {
        // Act
        var prefs = await _service.GetAsync(NewUserId());

        // Assert
        Assert.Equal(0.95, prefs.DefaultConfidenceLevel);
    }

    [Fact]
    public async Task GetAsync_UnknownUser_ReturnsDefaultModelTypeLinear()
    {
        // Act
        var prefs = await _service.GetAsync(NewUserId());

        // Assert
        Assert.Equal("Linear", prefs.DefaultModelType);
    }

    [Fact]
    public async Task GetAsync_UnknownUser_ReturnsDefaultTopN()
    {
        // Act
        var prefs = await _service.GetAsync(NewUserId());

        // Assert
        Assert.Equal(10, prefs.PreferredTopN);
    }

    [Fact]
    public async Task GetAsync_UnknownUser_ReturnsUserProvidedId()
    {
        // Act
        var id = NewUserId();
        var prefs = await _service.GetAsync(id);

        // Assert
        Assert.Equal(id, prefs.UserId);
    }

    [Fact]
    public async Task UpdateAsync_SetsAllFields()
    {
        // Arrange
        var id = NewUserId();
        await _service.GetAsync(id);

        // Act
        var prefs = await _service.UpdateAsync(id, UpdateRequest());

        // Assert
        Assert.Equal(12, prefs.DefaultHorizon);
        Assert.Equal(0.8, prefs.DefaultConfidenceLevel);
        Assert.Equal("ARIMA", prefs.DefaultModelType);
        Assert.False(prefs.ShowEnsembleView);
        Assert.False(prefs.ShowHotspotTimeline);
        Assert.True(prefs.EnabledTimeAnimation);
        Assert.Equal(25, prefs.PreferredTopN);
        Assert.Equal("ALB,TUN", prefs.PreferredPrecincts);
        Assert.Equal("Theft,Burglary", prefs.PreferredCrimeTypes);
    }

    [Fact]
    public async Task GetAsync_CachesPreferencesForSameUser()
    {
        // Arrange
        var id = NewUserId();

        // Act
        var first = await _service.GetAsync(id);
        var second = await _service.GetAsync(id);

        // Assert - second call returns equivalent preferences (records use value semantics)
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task UpdateAsync_ThenGet_ReturnsUpdatedPreferences()
    {
        // Arrange
        var id = NewUserId();
        await _service.GetAsync(id);

        // Act
        await _service.UpdateAsync(id, UpdateRequest());
        var fetched = await _service.GetAsync(id);

        // Assert
        Assert.Equal("ARIMA", fetched.DefaultModelType);
        Assert.Equal(25, fetched.PreferredTopN);
    }
}
