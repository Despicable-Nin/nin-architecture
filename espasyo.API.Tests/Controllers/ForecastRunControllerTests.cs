#pragma warning disable CS8602
#pragma warning disable CS8600
using System;
using System.Reflection;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class ForecastRunControllerTests
{
    private static readonly ForecastRunService SharedService = new();

    private static SaveForecastRunCommand NewRequest() => new("Q1", "{}");

    [Fact]
    public async Task SaveForecastRun_ReturnsCreated()
    {
        // Arrange
        var controller = new ForecastRunController(SharedService);

        // Act
        var result = await controller.SaveForecastRun(ForecastRunControllerTests.NewRequest());

        // Assert - returns Created(201)
        var created = Assert.IsType<CreatedResult>(result);
        Assert.Equal(201, created.StatusCode);
    }

    [Fact]
    public async Task GetForecastRuns_ReturnsOkWithItems()
    {
        // Arrange
        await SharedService.CreateAsync(ForecastRunControllerTests.NewRequest());
        var controller = new ForecastRunController(SharedService);

        // Act
        var result = await controller.GetForecastRuns(1, 10);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var totalProp = ok.Value.GetType().GetProperty("TotalCount");
        Assert.NotNull(totalProp);
        Assert.True(Convert.ToInt32(totalProp!.GetValue(ok.Value)) >= 1);
    }

    [Fact]
    public async Task GetForecastRuns_Empty_ReturnsZeroTotal()
    {
        // Arrange - reset shared static state first
        SharedService.Clear();
        var controller = new ForecastRunController(SharedService);

        // Act
        var result = await controller.GetForecastRuns(1, 10);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var totalProp = ok.Value.GetType().GetProperty("TotalCount");
        Assert.Equal(0, Convert.ToInt32(totalProp!.GetValue(ok.Value)));
    }

    [Fact]
    public async Task GetForecastResults_UnknownId_ReturnsNotFound()
    {
        // Act
        var result = await new ForecastRunController(SharedService).GetForecastResults(Guid.NewGuid());

        // Assert - no results -> NotFound(msg) -> NotFoundObjectResult
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetSpatialData_ReturnsOk()
    {
        // Act
        var result = await new ForecastRunController(SharedService).GetSpatialData(Guid.NewGuid());

        // Assert - placeholder spatial data is always Ok
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetTimeOfDayData_UnknownId_ReturnsNotFound()
    {
        // Act
        var result = await new ForecastRunController(SharedService).GetTimeOfDayData(Guid.NewGuid());

        // Assert - KeyNotFoundException -> NotFound(msg) -> NotFoundObjectResult
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetMonthlyRiskPeriods_UnknownId_ReturnsNotFound()
    {
        // Act
        var result = await new ForecastRunController(SharedService).GetMonthlyRiskPeriods(Guid.NewGuid());

        // Assert - empty periods -> NotFound(msg) -> NotFoundObjectResult
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetHistoricalData_UnknownId_ReturnsNotFound()
    {
        // Act
        var result = await new ForecastRunController(SharedService).GetHistoricalData(Guid.NewGuid());

        // Assert - KeyNotFoundException -> NotFound(msg) -> NotFoundObjectResult
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task EvaluateForecastRun_ReturnsOk()
    {
        // Act
        var result = await new ForecastRunController(SharedService).EvaluateForecastRun(Guid.NewGuid());

        // Assert - placeholder evaluation is always Ok
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteForecastRun_KnownId_ReturnsNoContent()
    {
        // Arrange - reset, then create a known run and delete that exact id
        SharedService.Clear();
        var created = await SharedService.CreateAsync(ForecastRunControllerTests.NewRequest());
        var controller = new ForecastRunController(SharedService);

        // Act
        var result = await controller.DeleteForecastRun(created.Id);

        // Assert - the run was created and is deletable -> NoContent(204)
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteForecastRun_UnknownId_ReturnsNotFound()
    {
        // Act
        var result = await new ForecastRunController(SharedService).DeleteForecastRun(Guid.NewGuid());

        // Assert - not found -> NotFound(msg) -> NotFoundObjectResult
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task SaveSnapshot_UnknownId_ReturnsBadRequest()
    {
        // Act
        var result = await new ForecastRunController(SharedService).SaveSnapshot(new SaveForecastSnapshotCommand(Guid.NewGuid(), "data"));

        // Assert - ArgumentException in service -> BadRequestObjectResult
        Assert.IsType<BadRequestObjectResult>(result);
    }
}
