#pragma warning disable CS8602
#pragma warning disable CS8600
using System;
using System.Linq;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class ManpowerControllerTests
{
    private readonly ManpowerService _service;
    private readonly ManpowerController _controller;

    public ManpowerControllerTests()
    {
        _service = new ManpowerService();
        _service.Clear();
        _controller = new ManpowerController(_service);
    }

    private static CreateManpowerCommand NewCommand() =>
        new(Guid.NewGuid(), "Downtown", 8, 1, "Active");

    [Fact]
    public async Task CreateManpower_ReturnsCreated()
    {
        // Act
        var result = await _controller.CreateManpower(NewCommand());

        // Assert - Created(201) with a Location pointing to the new allocation
        var created = Assert.IsType<CreatedResult>(result);
        Assert.Equal(201, created.StatusCode);
        Assert.NotNull(created.Location);
    }

    [Fact]
    public async Task CreateManpower_DuplicateShift_ReturnsConflict()
    {
        // Arrange - seed an allocation, then create the same precinct/shift again
        var command = NewCommand();
        await _service.CreateAsync(command);

        // Act - same precinct id + shift triggers the conflict guard
        var duplicate = new CreateManpowerCommand(command.PrecinctId, command.PrecinctName, command.HeadCount, command.Shift, command.Status);
        var result = await _controller.CreateManpower(duplicate);

        // Assert - the duplicate precinct/shift is rejected with 409
        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task GetManpower_ReturnsOk()
    {
        // Arrange - seed one allocation
        await _service.CreateAsync(NewCommand());

        // Act
        var result = await _controller.GetManpower();

        // Assert - Ok carrying the allocations
        var ok = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsAssignableFrom<ManpowerDto[]>(ok.Value);
        Assert.Single(list);
    }

    [Fact]
    public async Task GetManpower_ReturnsEmptyOk()
    {
        // Act
        var result = await _controller.GetManpower();

        // Assert - Ok carrying an empty array
        var ok = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsAssignableFrom<ManpowerDto[]>(ok.Value);
        Assert.Empty(list);
    }

    [Fact]
    public async Task GetManpowerById_Existing_ReturnsOk()
    {
        // Arrange - seed and read back the id
        var id = await _service.CreateAsync(NewCommand());

        // Act
        var result = await _controller.GetManpowerById(id);

        // Assert - Ok carrying the allocation
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetManpowerById_Unknown_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetManpowerById(Guid.NewGuid());

        // Assert - unknown id is not found
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetManpowerByPrecinct_Existing_ReturnsOk()
    {
        // Arrange - seed one allocation, then look it up by its precinct id
        var command = NewCommand();
        var id = await _service.CreateAsync(command);
        var precinctId = command.PrecinctId;

        // Act
        var result = await _controller.GetManpowerByPrecinct(precinctId);

        // Assert - Ok carrying the matching allocation
        var ok = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsAssignableFrom<System.Collections.Generic.List<ManpowerDto>>(ok.Value);
        Assert.Single(list);
        Assert.Equal(id, list[0].Id);
    }

    [Fact]
    public async Task GetManpowerByPrecinct_NoneReturning_ReturnsNotFound()
    {
        // Act - no allocations seeded, so precinct lookup returns not found
        var result = await _controller.GetManpowerByPrecinct(Guid.NewGuid());

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateManpower_Existing_ReturnsOk()
    {
        // Arrange - seed an allocation to update
        var id = await _service.CreateAsync(NewCommand());
        var update = new UpdateManpowerCommand(Id: id, HeadCount: 12, Status: "Inactive");

        // Act
        var result = await _controller.UpdateManpower(id, update);

        // Assert - Ok carrying the update confirmation
        var ok = Assert.IsType<OkObjectResult>(result);
        var msg = ok.Value.GetType().GetProperty("Message");
        Assert.NotNull(msg);
    }

    [Fact]
    public async Task UpdateManpower_Unknown_ReturnsNotFound()
    {
        // Act - no matching allocation, UpdateAsync returns false -> NotFound
        var update = new UpdateManpowerCommand(Id: Guid.NewGuid(), HeadCount: 12);
        var result = await _controller.UpdateManpower(Guid.NewGuid(), update);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetAvailableShifts_ReturnsOk()
    {
        // Act
        var result = await _controller.GetAvailableShifts();

        // Assert - Ok carrying the shift catalog
        var ok = Assert.IsType<OkObjectResult>(result);
        var shifts = Assert.IsAssignableFrom<ShiftInfo[]>(ok.Value);
        Assert.NotEmpty(shifts);
    }

    [Fact]
    public async Task GetPrecincts_ReturnsOk()
    {
        // Act
        var result = await _controller.GetPrecincts();

        // Assert - Ok carrying the precinct catalog
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }
}
