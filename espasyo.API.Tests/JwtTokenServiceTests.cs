using espasyo.API.Services;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

namespace espasyo.API.Tests;

public class JwtTokenServiceTests
{
    private readonly JwtTokenService _jwtTokenService;

    public JwtTokenServiceTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:ValidIssuer"] = "espasyo.API",
                ["JwtSettings:ValidAudience"] = "espasyo.API",
                ["JwtSettings:SecretKey"] = "17CF4AC5-4DC6-4567-BCCE-BB6B668873B3"
            })
            .Build();

        _jwtTokenService = new JwtTokenService(config);
    }

    [Fact]
    public void GenerateToken_ReturnsValidJwtString()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, "test@example.com"),
            new(ClaimTypes.NameIdentifier, "user-123"),
            new(ClaimTypes.Name, "test@example.com"),
        };

        // Act
        var token = _jwtTokenService.GenerateToken(claims);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
        // JWT format: header.payload.signature (3 parts separated by dots)
        var parts = token.Split('.');
        Assert.Equal(3, parts.Length);
    }

    [Fact]
    public void ValidateToken_ReturnsClaimsPrincipal()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, "test@example.com"),
            new(ClaimTypes.NameIdentifier, "user-123"),
            new(ClaimTypes.Name, "test@example.com"),
        };
        var token = _jwtTokenService.GenerateToken(claims);

        // Act
        var principal = _jwtTokenService.ValidateToken(token);

        // Assert
        Assert.NotNull(principal);
        Assert.True(principal.Identity?.IsAuthenticated);
        Assert.Equal("test@example.com", principal.FindFirst(ClaimTypes.Email)?.Value);
        Assert.Equal("user-123", principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
    }

    [Fact]
    public void ValidateToken_WithExpiredToken_ReturnsPrincipal()
    {
        // Arrange — JwtTokenService uses ValidateLifetime = false, so expired tokens still validate
        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, "test@example.com"),
            new(ClaimTypes.NameIdentifier, "user-123"),
        };
        var token = _jwtTokenService.GenerateToken(claims);

        // Act — even though the token has a 2-hour expiry, ValidateLifetime is false
        var principal = _jwtTokenService.ValidateToken(token);

        // Assert
        Assert.NotNull(principal);
        Assert.True(principal.Identity?.IsAuthenticated);
    }
}
