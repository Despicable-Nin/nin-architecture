namespace espasyo.API.Models;

public record LoginResponse(string Username, string Token, string RefreshToken);
