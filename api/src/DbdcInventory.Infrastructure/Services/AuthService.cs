using DbdcInventory.Application.DTOs.Auth;
using DbdcInventory.Application.Interfaces.Services;
using DbdcInventory.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace DbdcInventory.Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IJwtService jwtService,
    IConfiguration configuration) : IAuthService
{
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated.");

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
                throw new UnauthorizedAccessException("Account is temporarily locked. Please try again later.");
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var roles = await userManager.GetRolesAsync(user);
        var expirationMinutes = int.Parse(configuration["JwtSettings:ExpirationMinutes"] ?? "60");
        var token = jwtService.GenerateToken(user.Id, user.Email!, roles);

        return new AuthResponse(token, user.Email!, user.FullName, roles, DateTime.UtcNow.AddMinutes(expirationMinutes));
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await userManager.FindByEmailAsync(request.Email) is not null)
            throw new InvalidOperationException("An account with this email already exists.");

        var allowedRoles = new HashSet<string> { "Admin", "Manager", "Staff" };
        var role = allowedRoles.Contains(request.Role) ? request.Role : "Staff";

        var user = new ApplicationUser
        {
            Email = request.Email,
            UserName = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description);
            throw new InvalidOperationException(string.Join(" ", errors));
        }

        await userManager.AddToRoleAsync(user, role);

        var expirationMinutes = int.Parse(configuration["JwtSettings:ExpirationMinutes"] ?? "60");
        var token = jwtService.GenerateToken(user.Id, user.Email!, [role]);

        return new AuthResponse(token, user.Email!, user.FullName, [role], DateTime.UtcNow.AddMinutes(expirationMinutes));
    }
}
