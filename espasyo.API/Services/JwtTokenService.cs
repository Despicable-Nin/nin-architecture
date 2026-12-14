using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace espasyo.API.Services;

public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    private string Issuer => configuration["JwtSettings:ValidIssuer"]!;
    private string Audience => configuration["JwtSettings:ValidAudience"]!;
    private byte[] Key => Encoding.UTF8.GetBytes(configuration["JwtSettings:SecretKey"]!);

    public string GenerateToken(IEnumerable<Claim> claims)
    {
        var signingKey = new SymmetricSecurityKey(Key);
        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            expires: DateTime.Now.AddHours(2),
            claims: claims,
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal ValidateToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var principal = handler.ValidateToken(token, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = Issuer,
            ValidAudience = Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Key),
            ValidateLifetime = false
        }, out _);
        return principal;
    }
}
