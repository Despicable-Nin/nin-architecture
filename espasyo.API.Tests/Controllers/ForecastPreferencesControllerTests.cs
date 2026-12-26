#pragma warning disable CS8602
#pragma warning disable CS8600
using System;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Data;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class ForecastPreferencesControllerTests
{
    private static ApplicationDbContext _context = TestDbContextFactory.Create();
    private readonly ForecastPreferencesService _service;
    private readonly ForecastPreferencesController _controller;

    public ForecastPreferencesControllerTests()
    {
        _service = new(_context);
        _controller = new(_service);
    }

    [Fact]
    public async Task GetPreferences_ReturnsOkWithPrefs()
    {
        // Arrange - seed a fresh preference under a unique userId
        var userId = "test-user-get-" + Guid.NewGuid().ToString("N");
        await _service.GetAsync(userId);

        // Act
        var result = await _controller.GetPreferences(userId);

        // Assert - Ok carrying the ForecastPreferencesDto
        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<ForecastPreferencesDto>(ok.Value);
        Assert.Equal(userId, dto.UserId);
    }

    [Fact]
    public async Task UpdatePreferences_ReturnsOkWithUpdatedPrefs()
    {
        // Arrange - seed first so we start from defaults
        var userId = "test-user-update-" + Guid.NewGuid().ToString("N");
        await _service.GetAsync(userId);

        var request = new UpdatePreferencesRequest(DefaultHorizon: 12, DefaultModelType: "XGBoost");

        // Act
        var result = await _controller.UpdatePreferences(userId, request);

        // Assert - Ok carrying the updated prefs with the applied values
        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<ForecastPreferencesDto>(ok.Value);
        Assert.Equal(userId, dto.UserId);
        Assert.Equal(12, dto.DefaultHorizon);
        Assert.Equal("XGBoost", dto.DefaultModelType);
    }
}
