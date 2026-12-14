using System.Security.Claims;

namespace espasyo.API.Services;

public interface IJwtTokenService
{
    string GenerateToken(IEnumerable<Claim> claims);
    ClaimsPrincipal ValidateToken(string token);
}
