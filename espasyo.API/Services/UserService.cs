using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using espasyo.API.Models;

namespace espasyo.API.Services;

public class UserService(JwtTokenService jwtTokenService) : IUserService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // TODO: Replace with real user store lookup (e.g., SQLite/SQL Server via EF Core in espasyo.API)
        // For now, accept any non-empty credentials for discovery phase
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Email and password are required.");

        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, request.Email),
            new(ClaimTypes.NameIdentifier, request.Email),
            new(ClaimTypes.Name, request.Email),
            new(ClaimTypes.Role, "User"),
        };

        var token = jwtTokenService.GenerateToken(claims);
        var refreshToken = Guid.NewGuid().ToString().Replace("-", string.Empty).ToUpper();

        return new LoginResponse(request.Email, token, refreshToken);
    }

    public async Task<RefreshTokenResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new ArgumentException("Refresh token is required.");

        var principal = jwtTokenService.ValidateToken(request.RefreshToken);
        if (principal == null || !principal.Identity?.IsAuthenticated == true)
            throw new UnauthorizedAccessException("Invalid refresh token");

        var username = principal.FindFirst(ClaimTypes.Name)?.Value;
        if (string.IsNullOrWhiteSpace(username))
            throw new UnauthorizedAccessException("Invalid token payload");

        var claims = principal.Claims.Where(c => c.Type != JwtRegisteredClaimNames.Jti)
            .Select(c => new Claim(c.Type, c.Value)).ToList();

        claims.Add(new Claim(ClaimTypes.NameIdentifier, username));

        var newToken = jwtTokenService.GenerateToken(claims);
        var newRefreshToken = Guid.NewGuid().ToString().Replace("-", string.Empty).ToUpper();

        return new RefreshTokenResponse(newToken, newRefreshToken);
    }
}
