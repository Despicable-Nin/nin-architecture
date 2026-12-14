using System.Security.Claims;
using espasyo.API.Models;
using espasyo.API.Services;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace espasyo.API.Tests;

public class UserServiceTests
{
    private readonly Mock<UserManager<IdentityUser>> _userManagerMock;
    private readonly Mock<IJwtTokenService> _jwtTokenServiceMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        var userStore = new Mock<IUserStore<IdentityUser>>();
        _userManagerMock = new Mock<UserManager<IdentityUser>>(userStore.Object, null, null, null, null, null, null, null, null);
        _jwtTokenServiceMock = new Mock<IJwtTokenService>();
        _userService = new UserService(_jwtTokenServiceMock.Object, _userManagerMock.Object);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsLoginResponse()
    {
        // Arrange
        var email = "admin@example.com";
        var password = "Admin@123";
        var user = new IdentityUser { UserName = email, Email = email, NormalizedEmail = email.ToUpper(), NormalizedUserName = email.ToUpper(), Id = "user-123" };

        _userManagerMock.Setup(m => m.FindByEmailAsync(email)).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, password)).ReturnsAsync(true);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin", "User" });
        _jwtTokenServiceMock.Setup(j => j.GenerateToken(It.IsAny<IEnumerable<Claim>>())).Returns("mock-jwt-token");

        // Act
        var result = await _userService.LoginAsync(new LoginRequest(email, password));

        // Assert
        Assert.Equal(email.ToUpper(), result.Username);
        Assert.Equal("mock-jwt-token", result.Token);
        Assert.NotNull(result.RefreshToken);
        Assert.NotEmpty(result.RefreshToken);

        _userManagerMock.Verify(m => m.FindByEmailAsync(email), Times.Once);
        _userManagerMock.Verify(m => m.CheckPasswordAsync(user, password), Times.Once);
        _userManagerMock.Verify(m => m.GetRolesAsync(user), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidEmail_ReturnsUnauthorized()
    {
        // Arrange
        var email = "nonexistent@example.com";
        _userManagerMock.Setup(m => m.FindByEmailAsync(email)).ReturnsAsync((IdentityUser?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _userService.LoginAsync(new LoginRequest(email, "any-password")));

        _userManagerMock.Verify(m => m.FindByEmailAsync(email), Times.Once);
        _userManagerMock.Verify(m => m.CheckPasswordAsync(It.IsAny<IdentityUser>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ReturnsUnauthorized()
    {
        // Arrange
        var email = "admin@example.com";
        var user = new IdentityUser { UserName = email, Email = email, NormalizedEmail = email.ToUpper(), Id = "user-123" };

        _userManagerMock.Setup(m => m.FindByEmailAsync(email)).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, "wrong-password")).ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _userService.LoginAsync(new LoginRequest(email, "wrong-password")));

        _userManagerMock.Verify(m => m.FindByEmailAsync(email), Times.Once);
        _userManagerMock.Verify(m => m.CheckPasswordAsync(user, "wrong-password"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithRoles_IncludesRoleClaim()
    {
        // Arrange
        var email = "admin@example.com";
        var password = "Admin@123";
        var user = new IdentityUser { UserName = email, Email = email, NormalizedEmail = email.ToUpper(), Id = "user-123" };
        var roles = new List<string> { "Admin" };

        _userManagerMock.Setup(m => m.FindByEmailAsync(email)).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, password)).ReturnsAsync(true);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(roles);
        _jwtTokenServiceMock.Setup(j => j.GenerateToken(It.IsAny<IEnumerable<Claim>>())).Returns("mock-jwt-token");

        // Act
        await _userService.LoginAsync(new LoginRequest(email, password));

        // Assert — verify GenerateToken was called with a Role claim containing "Admin"
        _jwtTokenServiceMock.Verify(j => j.GenerateToken(
            It.Is<IEnumerable<Claim>>(claims => claims.Any(c => c.Type == ClaimTypes.Role && c.Value == "Admin"))), Times.Once);
    }

    [Fact]
    public async Task RefreshTokenAsync_WithValidToken_ReFetchesUserAndReturnsNewToken()
    {
        // Arrange
        var username = "admin@example.com";
        var oldRefreshToken = "old-refresh-token";
        var user = new IdentityUser { UserName = username, Email = username, NormalizedEmail = username.ToUpper(), Id = "user-123" };

        var principal = new System.Security.Claims.ClaimsPrincipal(new[]
        {
            new System.Security.Claims.ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Email, username.ToUpper()),
                new Claim(ClaimTypes.NameIdentifier, user.Id)
            }, "mock")
        });

        _jwtTokenServiceMock.Setup(j => j.ValidateToken(oldRefreshToken)).Returns(principal);
        _userManagerMock.Setup(m => m.FindByNameAsync(username)).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });
        _jwtTokenServiceMock.Setup(j => j.GenerateToken(It.IsAny<IEnumerable<Claim>>())).Returns("new-mock-jwt-token");

        // Act
        var result = await _userService.RefreshTokenAsync(new RefreshTokenRequest(oldRefreshToken));

        // Assert
        Assert.Equal("new-mock-jwt-token", result.Token);
        Assert.NotNull(result.RefreshToken);
        Assert.NotEmpty(result.RefreshToken);

        _userManagerMock.Verify(m => m.FindByNameAsync(username), Times.Once);
        _userManagerMock.Verify(m => m.GetRolesAsync(user), Times.Once);
    }

    [Fact]
    public async Task RefreshTokenAsync_WithDeletedUser_ReturnsUnauthorized()
    {
        // Arrange
        var username = "deleted@example.com";
        var oldRefreshToken = "old-refresh-token";

        var principal = new System.Security.Claims.ClaimsPrincipal(new[]
        {
            new System.Security.Claims.ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, username)
            }, "mock")
        });

        _jwtTokenServiceMock.Setup(j => j.ValidateToken(oldRefreshToken)).Returns(principal);
        _userManagerMock.Setup(m => m.FindByNameAsync(username)).ReturnsAsync((IdentityUser?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _userService.RefreshTokenAsync(new RefreshTokenRequest(oldRefreshToken)));

        _userManagerMock.Verify(m => m.FindByNameAsync(username), Times.Once);
    }
}
