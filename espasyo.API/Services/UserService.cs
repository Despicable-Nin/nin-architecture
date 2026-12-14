using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using espasyo.API.Models;
using Microsoft.AspNetCore.Identity;

namespace espasyo.API.Services;

public class UserService(IJwtTokenService jwtTokenService, UserManager<IdentityUser> userManager) : IUserService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Email and password are required.");

        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
            throw new UnauthorizedAccessException("Invalid email or password");

        var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordValid)
            throw new UnauthorizedAccessException("Invalid email or password");

        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, user.NormalizedEmail!),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Role, string.Join(",", roles)),
        };

        var token = jwtTokenService.GenerateToken(claims);
        var refreshToken = Guid.NewGuid().ToString().Replace("-", string.Empty).ToUpper();

        return new LoginResponse(user.NormalizedUserName!, token, refreshToken);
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

        // Re-fetch user from Identity store (mirror WebAPI's refresh flow)
        var user = await userManager.FindByNameAsync(username);
        if (user == null)
            throw new UnauthorizedAccessException("User not found");

        // Re-resolve roles fresh (not from old token payload)
        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, user.NormalizedEmail!),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Role, string.Join(",", roles)),
        };

        var newToken = jwtTokenService.GenerateToken(claims);
        var newRefreshToken = Guid.NewGuid().ToString().Replace("-", string.Empty).ToUpper();

        return new RefreshTokenResponse(newToken, newRefreshToken);
    }
}
