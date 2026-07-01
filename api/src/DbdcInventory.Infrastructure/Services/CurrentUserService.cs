using DbdcInventory.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace DbdcInventory.Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private readonly ClaimsPrincipal? _user = httpContextAccessor.HttpContext?.User;

    public string? UserId =>
        _user?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? _user?.FindFirstValue(JwtClaimTypes.Sub);

    public string? Email =>
        _user?.FindFirstValue(ClaimTypes.Email)
        ?? _user?.FindFirstValue(JwtClaimTypes.Email);

    public bool IsAuthenticated => _user?.Identity?.IsAuthenticated ?? false;

    private static class JwtClaimTypes
    {
        public const string Sub = "sub";
        public const string Email = "email";
    }
}
