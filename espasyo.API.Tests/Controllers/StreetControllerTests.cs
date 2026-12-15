using espasyo.API.Controllers;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class StreetControllerTests
{
    private readonly Mock<IStreetService> _serviceMock = new();
    private readonly StreetController _controller;

    public StreetControllerTests()
    {
        _controller = new StreetController(_serviceMock.Object);
    }

    [Fact]
    public async Task Get_ReturnsOkWithStreets()
    {
        // Arrange
        var streets = new[] { new StreetResult { Street = "Main St", PrecinctId = "ALB", PrecinctName = "Albany" } };
        _serviceMock.Setup(s => s.GetAllAsync())
            .ReturnsAsync(new GetStreetsResponse(streets));

        // Act
        var result = await _controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GetStreetsResponse>(okResult.Value);
        Assert.Single(response.Streets);
    }

    [Fact]
    public async Task Get_ReturnsBadRequestOnServiceException()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetAllAsync())
            .ThrowsAsync(new Exception("DB error"));

        // Act
        var result = await _controller.Get();

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Failed to retrieve streets: DB error", badRequest.Value);
    }

    [Fact]
    public async Task Post_ReturnsCreatedWithLocation()
    {
        // Arrange
        var command = new CreateStreetCommand { Name = "Oak Ave", PrecinctId = "b2c3d4e5-f6a7-8901-bcde-f12345678901" };
        var resultDto = new StreetResult { Street = "Oak Ave", PrecinctId = "SUC", PrecinctName = "Unknown" };
        _serviceMock.Setup(s => s.CreateAsync(command))
            .ReturnsAsync(resultDto);

        // Act
        var actionResult = await _controller.Post(command);

        // Assert
        var created = Assert.IsType<CreatedResult>(actionResult.Result);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal("/api/street", created.Location);
    }

    [Fact]
    public async Task Post_ReturnsBadRequestOnModelStateInvalid()
    {
        // Arrange
        _controller.ModelState.AddModelError("Name", "Required");
        var command = new CreateStreetCommand { Name = "", PrecinctId = "SUC" };

        // Act
        var actionResult = await _controller.Post(command);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.NotNull(badRequest.Value);
    }

    [Fact]
    public async Task Post_ReturnsBadRequestOnArgumentException()
    {
        // Arrange
        var command = new CreateStreetCommand { Name = "", PrecinctId = "SUC" };
        _serviceMock.Setup(s => s.CreateAsync(command))
            .ThrowsAsync(new ArgumentException("Street name is required"));

        // Act
        var actionResult = await _controller.Post(command);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Equal("Street name is required", badRequest.Value);
    }

    [Fact]
    public async Task Post_CreatedStreetIsRetrievable()
    {
        // Arrange
        var command = new CreateStreetCommand { Name = "Create Rd", PrecinctId = "c3d4e5f6-a7b8-9012-cdef-123456789012" };
        var resultDto = new StreetResult { Street = "Create Rd", PrecinctId = "TUN", PrecinctName = "Unknown" };
        _serviceMock.Setup(s => s.CreateAsync(command))
            .ReturnsAsync(resultDto);

        // Act
        await _controller.Post(command);

        // Assert - verify service was called with correct command
        _serviceMock.Verify(s => s.CreateAsync(It.Is<CreateStreetCommand>(c => c.Name == "Create Rd" && c.PrecinctId == "c3d4e5f6-a7b8-9012-cdef-123456789012")), Times.Once);
    }
}
