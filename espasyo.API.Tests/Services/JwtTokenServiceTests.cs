using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using espasyo.API.Services;
using Xunit;

namespace espasyo.API.Tests.Services;

public class JwtTokenServiceTests
{
    private const string SecretKey = "ThisIsASuperSecretKeyThatIsAtLeast64BytesLong!!!123";
    private const string Issuer = "test-issuer";
    private const string Audience = "test-audience";

    private static IConfiguration BuildConfig()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:ValidIssuer"] = Issuer,
                ["JwtSettings:ValidAudience"] = Audience,
                ["JwtSettings:SecretKey"] = SecretKey
            })
            .Build();
    }

    private static IEnumerable<Claim> SampleClaims() => new[]
    {
        new Claim(ClaimTypes.Email, "user@example.com"),
        new Claim(ClaimTypes.Role, "Admin")
    };

    [Fact]
    public void GenerateToken_WithClaims_ReturnsNonEmptyToken()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act
        var token = service.GenerateToken(SampleClaims());

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public void GenerateToken_TokenHasThreeSegments()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act
        var token = service.GenerateToken(SampleClaims());

        // Assert
        var segments = token.Split('.');
        Assert.Equal(3, segments.Length);
    }

    [Fact]
    public void GenerateToken_TokenHeaderIsHmacSha256()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act
        var token = service.GenerateToken(SampleClaims());

        // Assert
        var header = Base64UrlDecode(token.Split('.')[0]);
        var decoded = Encoding.UTF8.GetString(header);
        Assert.Contains("HS256", decoded);
    }

    [Fact]
    public void GenerateToken_TokenEmbedsIssuer()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act
        var token = service.GenerateToken(SampleClaims());

        // Assert - the JWT payload JSON contains the issuer
        var payload = token.Split('.')[1];
        var json = Base64UrlDecode(payload);
        var payloadText = Encoding.UTF8.GetString(json);
        Assert.Contains(Issuer, payloadText);
    }

    [Fact]
    public void GenerateToken_TokenEmbedsAudience()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act
        var token = service.GenerateToken(SampleClaims());

        // Assert - the JWT payload JSON contains the audience
        var payload = token.Split('.')[1];
        var json = Base64UrlDecode(payload);
        var payloadText = Encoding.UTF8.GetString(json);
        Assert.Contains(Audience, payloadText);
    }

    [Fact]
    public void GenerateToken_IsDeterministicForSameClaims()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act
        var token1 = service.GenerateToken(SampleClaims());
        var token2 = service.GenerateToken(SampleClaims());

        // Assert - the service has no random component
        Assert.Equal(token1, token2);
    }

    [Fact]
    public void GenerateToken_WithDifferentIssuerProduceDifferentTokens()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());
        var otherConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:ValidIssuer"] = "other-issuer",
                ["JwtSettings:ValidAudience"] = Audience,
                ["JwtSettings:SecretKey"] = SecretKey
            })
            .Build();
        var otherService = new JwtTokenService(otherConfig);

        // Act
        var token1 = service.GenerateToken(SampleClaims());
        var token2 = otherService.GenerateToken(SampleClaims());

        // Assert
        Assert.NotEqual(token1, token2);
    }

    [Fact]
    public void GenerateToken_WithDifferentKeyProducesDifferentTokens()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());
        var otherConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:ValidIssuer"] = Issuer,
                ["JwtSettings:ValidAudience"] = Audience,
                ["JwtSettings:SecretKey"] = "ACompletelyDifferentSecretKeyThatIs64CharsLong!!!456"
            })
            .Build();
        var otherService = new JwtTokenService(otherConfig);

        // Act
        var token1 = service.GenerateToken(SampleClaims());
        var token2 = otherService.GenerateToken(SampleClaims());

        // Assert
        Assert.NotEqual(token1, token2);
    }

    [Fact]
    public void GenerateToken_WithNoClaims_ReturnsValidToken()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act
        var token = service.GenerateToken(new Claim[0]);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }

    [Fact]
    public void ValidateToken_WithValidToken_ReturnsAuthenticatedPrincipal()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());
        var token = service.GenerateToken(SampleClaims());

        // Act
        var principal = service.ValidateToken(token);

        // Assert
        Assert.NotNull(principal);
        Assert.NotNull(principal!.Identity);
        Assert.True(principal.Identity.IsAuthenticated);
    }

    [Fact]
    public void ValidateToken_WithValidToken_ExtractsEmailClaim()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());
        var token = service.GenerateToken(SampleClaims());

        // Act
        var principal = service.ValidateToken(token);

        // Assert
        Assert.NotNull(principal);
        Assert.Contains(principal!.Claims,
            c => c.Value == "user@example.com" ||
                 c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress");
    }

    [Fact]
    public void ValidateToken_WithValidToken_ExtractsRoleClaim()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());
        var token = service.GenerateToken(SampleClaims());

        // Act
        var principal = service.ValidateToken(token);

        // Assert
        Assert.NotNull(principal);
        Assert.Contains(principal!.Claims,
            c => c.Value == "Admin" ||
                 c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
    }

    [Fact]
    public void ValidateToken_WithMalformedToken_ThrowsSecurityTokenMalformedException()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act & Assert
        var ex = Assert.Throws<Microsoft.IdentityModel.Tokens.SecurityTokenMalformedException>(
            () => service.ValidateToken("not-a-jwt"));
        Assert.Contains("IDX12741", ex.Message);
    }

    [Fact]
    public void ValidateToken_WithEmptyToken_ThrowsArgumentNullException()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => service.ValidateToken(""));
    }

    [Fact]
    public void ValidateToken_WithInvalidSignature_ThrowsSecurityTokenSignatureKeyNotFoundException()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());
        var token = service.GenerateToken(SampleClaims());

        var otherConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:ValidIssuer"] = Issuer,
                ["JwtSettings:ValidAudience"] = Audience,
                ["JwtSettings:SecretKey"] = "ACompletelyDifferentSecretKeyThatIs64CharsLong!!!456"
            })
            .Build();
        var otherService = new JwtTokenService(otherConfig);

        // Act & Assert
        var ex = Assert.Throws<Microsoft.IdentityModel.Tokens.SecurityTokenSignatureKeyNotFoundException>(
            () => otherService.ValidateToken(token));
        Assert.Contains("IDX10517", ex.Message);
    }

    [Fact]
    public void ValidateToken_WithWrongIssuer_ThrowsSecurityTokenInvalidIssuerException()
    {
        // Arrange
        var service = new JwtTokenService(BuildConfig());
        var token = service.GenerateToken(SampleClaims());

        var otherConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:ValidIssuer"] = "other-issuer",
                ["JwtSettings:ValidAudience"] = Audience,
                ["JwtSettings:SecretKey"] = SecretKey
            })
            .Build();
        var otherService = new JwtTokenService(otherConfig);

        // Act & Assert
        var ex = Assert.Throws<Microsoft.IdentityModel.Tokens.SecurityTokenInvalidIssuerException>(
            () => otherService.ValidateToken(token));
        Assert.Contains("IDX10205", ex.Message);
    }

    private static byte[] Base64UrlDecode(string s)
    {
        var d = s.Replace('-', '+').Replace('_', '/');
        switch (d.Length % 4)
        {
            case 2: d += "=="; break;
            case 3: d += "="; break;
        }
        return Convert.FromBase64String(d);
    }
}
