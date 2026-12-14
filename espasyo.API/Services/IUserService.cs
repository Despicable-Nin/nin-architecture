using System.Security.Claims;
using espasyo.API.Models;

namespace espasyo.API.Services;

public interface IUserService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<RefreshTokenResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default);
}
