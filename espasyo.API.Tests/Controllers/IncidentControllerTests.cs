using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

#pragma warning disable CS8602
#pragma warning disable CS8600

namespace espasyo.API.Tests.Controllers;

public class IncidentControllerTests
{
    private readonly IncidentController _controller;

    public IncidentControllerTests()
    {
        // Fresh service + explicit clear for isolation from other tests' static state
        var service = new IncidentService();
        service.ClearAsync().GetAwaiter().GetResult();
        _controller = new IncidentController(service);
    }

    private static CreateIncidentCommand NewCommand() => new("Car Theft", "Stolen from parking", "Theft", "Medium", 14.5, 121.2);

    [Fact]
    public async Task Post_ReturnsCreatedWithId()
    {
        // Act
        var result = await _controller.Post(NewCommand());

        // Assert - Created(201) with an Id in the location body
        var created = Assert.IsType<CreatedResult>(result);
        Assert.Equal(201, created.StatusCode);
        var idProp = created.Value.GetType().GetProperty("Id");
        Assert.NotNull(idProp);
        Assert.NotEqual(Guid.Empty, (Guid)idProp!.GetValue(created.Value)!);
    }

    [Fact]
    public async Task BulkCreate_ReturnsOkWithCount()
    {
        // Act
        var result = await _controller.BulkCreate(new BulkCreateIncidentsCommand(new[] { NewCommand(), NewCommand() }));

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var countProp = ok.Value.GetType().GetProperty("CreatedCount");
        Assert.NotNull(countProp);
        Assert.Equal(2, countProp!.GetValue(ok.Value));
    }

    [Fact]
    public async Task GetPaginated_ReturnsOkWithItems()
    {
        // Arrange - seed one incident first
        await _controller.Post(NewCommand());

        // Act
        var result = await _controller.GetPaginated("", 1, 10);

        // Assert - Ok, and the seeded item is present in Items
        var ok = Assert.IsType<OkObjectResult>(result);
        var totalProp = ok.Value.GetType().GetProperty("TotalCount");
        Assert.NotNull(totalProp);
        Assert.True(Convert.ToInt32(totalProp!.GetValue(ok.Value)) >= 1);
        var itemsProp = ok.Value.GetType().GetProperty("Items");
        var items = Assert.IsAssignableFrom<System.Collections.IEnumerable>(itemsProp!.GetValue(ok.Value));
        Assert.NotNull(items);
        Assert.NotEmpty(items.Cast<IncidentDto>().ToArray());
    }

    [Fact]
    public async Task GetPaginated_SearchFiltersByTitle()
    {
        // Arrange
        await _controller.Post(new CreateIncidentCommand("Alpha Report", null, "Theft", "Low", 14.0, 121.0));
        await _controller.Post(new CreateIncidentCommand("Beta Report", null, "Theft", "Low", 14.0, 121.0));

        // Act
        var result = await _controller.GetPaginated("Alpha", 1, 10);

        // Assert - only the matching title is returned
        var ok = Assert.IsType<OkObjectResult>(result);
        var itemsProp = ok.Value.GetType().GetProperty("Items");
        var titles = ((System.Collections.IEnumerable)itemsProp!.GetValue(ok.Value)!)
            .Cast<IncidentDto>().Select(i => i.Title).ToArray();
        Assert.Single(titles);
        Assert.Equal("Alpha Report", titles[0]);
    }

    [Fact]
    public async Task GetById_KnownId_ReturnsOk()
    {
        // Arrange
        var id = await _controller.Post(NewCommand());
        var created = Assert.IsType<CreatedResult>(id);
        var guid = (Guid)created.Value.GetType().GetProperty("Id")!.GetValue(created.Value)!;

        // Act
        var result = await _controller.GetById(guid);

        // Assert - Ok carrying the incident
        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<IncidentDto>(ok.Value);
        Assert.Equal(guid, dto.Id);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetById(Guid.NewGuid());

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetEnums_ReturnsOk()
    {
        // Act
        var result = await _controller.GetEnums(null);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var crimeTypesProp = ok.Value.GetType().GetProperty("CrimeTypes");
        Assert.NotNull(crimeTypesProp);
    }

    [Fact]
    public async Task GenerateClusters_ReturnsOk()
    {
        // Act
        var result = await _controller.GenerateClusters();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GenerateGroupedClusters_ReturnsOk()
    {
        // Act
        var result = await _controller.GenerateGroupedClusters();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        // Arrange
        await _controller.Post(NewCommand());

        // Act
        var result = await _controller.Delete();

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DetectAnomalies_ReturnsOk()
    {
        // Act
        var result = await _controller.DetectAnomalies(new DetectAnomaliesCommand(Array.Empty<ClusterGroup>(), 3.0));

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ValidateForecastModel_ReturnsOk()
    {
        // Act
        var result = await _controller.ValidateForecastModel(new ValidateForecastModelCommand(
            Array.Empty<ClusterGroup>(), 12, 0.95, "Linear", false, false, false, false, false, null, null));

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }
}
