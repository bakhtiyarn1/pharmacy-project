using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Pharmacy.Application.Auth.DTOs;
using Pharmacy.Application.Interfaces;

namespace Pharmacy.Infrastructure.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    IOptions<JwtSettings> jwtOptions,
    IPharmacyDbContext dbContext) : IIdentityService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task<AuthResult> RegisterAsync(string email, string password, string? fullName, CancellationToken cancellationToken = default)
    {
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is not null)
            throw new ApplicationException("User with this email already exists");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Registration failed: {errors}");
        }

        await userManager.AddToRoleAsync(user, "User");

        var token = await GenerateJwtToken(user);
        return new AuthResult(token, user.Id, user.Email!);
    }

    public async Task<AuthResult> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            throw new ApplicationException("Invalid email or password");

        var validPassword = await userManager.CheckPasswordAsync(user, password);
        if (!validPassword)
            throw new ApplicationException("Invalid email or password");

        var token = await GenerateJwtToken(user);
        return new AuthResult(token, user.Id, user.Email!);
    }

    public async Task AssignRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new ApplicationException($"User with ID {userId} not found");

        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }

    private async Task<string> GenerateJwtToken(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        if (user.FullName is not null)
            claims.Add(new Claim("fullName", user.FullName));

        var ownedPharmacyIds = await dbContext.Pharmacies
            .AsNoTracking()
            .Where(p => p.OwnerId == user.Id)
            .Select(p => p.Id)
            .ToListAsync();

        claims.AddRange(ownedPharmacyIds.Select(id => new Claim("pharmacy_id", id.ToString())));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
