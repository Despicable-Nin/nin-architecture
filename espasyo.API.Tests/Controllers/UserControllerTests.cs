using System;
using System.Threading.Tasks;
using espasyo.API.Controllers;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace espasyo.API.Tests.Controllers;

public class UserControllerTests
{
    private readonly Mock<IUserService> _userServiceMock = new();
    private readonly UserController _controller;

    public UserControllerTests()
    {
        _controller = new UserController(_userServiceMock.Object);
    }

    [Fact]
    public async Task Login_ValidRequest_ReturnsOkWithResponse()
    {
        // Arrange
        var request = new LoginRequest("user@example.com", "Password123!");
        _userServiceMock.Setup(s => s.LoginAsync(request))
            .ReturnsAsync(new LoginResponse("user@example.com", "jwt-token-123", "REFRESH-123"));

        // Act
        var result = await _controller.Login(request);

        // Assert - OkObjectResult carrying the LoginResponse
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, ok.StatusCode);
        var response = Assert.IsType<LoginResponse>(ok.Value);
        Assert.Equal("user@example.com", response.Username);
        Assert.Equal("jwt-token-123", response.Token);
        Assert.Equal("REFRESH-123", response.RefreshToken);
    }

    [Fact]
    public async Task Login_InvalidModel_ReturnsBadRequest()
    {
        // Arrange - invalidate the model so the controller short-circuits
        _controller.ModelState.AddModelError("Email", "Required");

        // Act
        var result = await _controller.Login(new LoginRequest("", ""));

        // Assert - a 400 is returned
        var badResult = Assert.IsAssignableFrom<ObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task Login_ServiceThrows_ArgumentException_ReturnsBadRequest()
    {
        // Arrange
        _userServiceMock.Setup(s => s.LoginAsync(It.IsAny<LoginRequest>()))
            .ThrowsAsync(new ArgumentException("Email and password are required."));

        // Act
        var result = await _controller.Login(new LoginRequest("", ""));

        // Assert - ArgumentException is mapped to 400
        var badResult = Assert.IsAssignableFrom<ObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
    }

    [Fact]
    public async Task RefreshToken_MissingToken_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.RefreshToken(new RefreshTokenRequest(""));

        // Assert - bad/empty refresh token is rejected before calling the service
        var badResult = Assert.IsAssignableFrom<ObjectResult>(result);
        Assert.Equal(400, badResult.StatusCode);
        _userServiceMock.Verify(s => s.RefreshTokenAsync(It.IsAny<RefreshTokenRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RefreshToken_ValidRequest_ReturnsOkWithResponse()
    {
        // Arrange
        var request = new RefreshTokenRequest("refresh-token-abc");
        _userServiceMock.Setup(s => s.RefreshTokenAsync(request, default))
            .ReturnsAsync(new RefreshTokenResponse("new-jwt-token", "NEW-REFRESH"));

        // Act
        var result = await _controller.RefreshToken(request);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, ok.StatusCode);
        var response = Assert.IsType<RefreshTokenResponse>(ok.Value);
        Assert.Equal("new-jwt-token", response.Token);
        Assert.Equal("NEW-REFRESH", response.RefreshToken);
    }

    [Fact]
    public async Task RefreshToken_ServiceThrows_UnauthorizedAccessException_ReturnsUnauthorized()
    {
        // Arrange
        _userServiceMock.Setup(s => s.RefreshTokenAsync(It.IsAny<RefreshTokenRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Invalid refresh token"));

        // Act
        var result = await _controller.RefreshToken(new RefreshTokenRequest("stale-token"));

        // Assert - unauthorized exception is mapped to 401
        var authResult = Assert.IsAssignableFrom<ObjectResult>(result);
        Assert.Equal(401, authResult.StatusCode);
    }
}
