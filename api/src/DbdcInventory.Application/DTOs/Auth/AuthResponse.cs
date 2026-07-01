namespace DbdcInventory.Application.DTOs.Auth;

public record AuthResponse(
    string Token,
    string Email,
    string FullName,
    IEnumerable<string> Roles,
    DateTime ExpiresAt
);
