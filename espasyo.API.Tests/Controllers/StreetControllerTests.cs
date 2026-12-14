using espasyo.API.Controllers;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class StreetControllerTests
{
    private readonly StreetService _service;
    private readonly StreetController _controller;

    public StreetControllerTests()
    {
        // StreetService holds static state across tests; reset for isolation.
        _service = new StreetService();
        _service.Clear();
        _controller = new StreetController(_service);
    }

    [Fact]
    public async Task Get_ReturnsOkWithStreets()
    {
        // Arrange - seed a street directly in the service
        await _service.CreateAsync(new CreateStreetCommand("Main Rd", "ALB"));

        // Act
        var result = await _controller.Get();

        // Assert - Ok carrying the seeded street(s)
        var ok = Assert.IsType<OkObjectResult>(result);
        var streets = Assert.IsAssignableFrom<System.Collections.IEnumerable>(ok.Value);
        Assert.Single(streets.Cast<object>().ToList());
    }

    [Fact]
    public async Task Post_ReturnsCreatedWithLocation()
    {
        // Act
        var result = await _controller.Post(new CreateStreetCommand("Side St", "SUC"));

        // Assert - Created(201) with a Location header pointing to the new street
        var created = Assert.IsType<CreatedResult>(result);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal("/api/street", created.Location);
    }

    [Fact]
    public async Task Post_CreatedStreetIsRetrievable()
    {
        // Act
        await _controller.Post(new CreateStreetCommand("Create Rd", "TUN"));

        // Assert - the street now appears in GetAll
        var all = await _service.GetAllAsync();
        Assert.All(all, s => Assert.NotEqual(Guid.Empty, s.Id));
        Assert.Contains(all, s => s.Name == "Create Rd" && s.PrecinctCode == "TUN");
    }
}
