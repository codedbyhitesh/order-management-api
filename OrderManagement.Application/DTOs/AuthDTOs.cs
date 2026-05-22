namespace OrderManagement.Application.DTOs;

public record RegisterRequest(string FullName, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string AccessToken, string RefreshToken, string FullName, string Email);
public record RefreshTokenRequest(string RefreshToken);
