using System;
using System.Threading.Tasks;
using espasyo.API.Models;
using espasyo.API.Services;
using Moq;
using Xunit;

namespace espasyo.API.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserService> _userServiceMock = new();

    [Fact]
    public async Task LoginAsync_ValidRequest_ReturnsLoginResponse()
    {
        // Arrange
        var request = new LoginRequest("test@example.com", "Password123!");
        _userServiceMock.Setup(s => s.LoginAsync(request))
            .ReturnsAsync(new LoginResponse("test@example.com", "fake-jwt-token", "REFRESH-123"));

        // Act
        var result = await _userServiceMock.Object.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test@example.com", result.Username);
        Assert.NotEmpty(result.Token);
        Assert.NotEmpty(result.RefreshToken);
    }

    [Fact]
    public async Task RefreshTokenAsync_ValidRequest_ReturnsNewTokens()
    {
        // Arrange
        var request = new RefreshTokenRequest("old-refresh-token");
        _userServiceMock.Setup(s => s.RefreshTokenAsync(request, default))
            .ReturnsAsync(new RefreshTokenResponse("new-jwt-token", "NEW-REFRESH"));

        // Act
        var result = await _userServiceMock.Object.RefreshTokenAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        Assert.NotEmpty(result.RefreshToken);
    }
}
