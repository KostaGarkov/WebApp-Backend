using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.DTOs.Users;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebApp.Data;

namespace WebApp.Services;
public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly ITranslationService _tr;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, ITranslationService tr, IConfiguration config)
    {
        _db = db;
        _tr = tr;
        _config = config;
    }

    public async Task<LoginResponse?> Login(string email, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);
        if (user == null) return null;

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        var token = await GenerateJwt(user);

        return new LoginResponse
        {
            Token = token,
            Username = user.Username,
            Email = user.Email
        };
    }

    private async Task<string> GenerateJwt(User user)
    {
        var keyString = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("Auth Service Jwt:Key is missing in configuration");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var lang = _tr.GetCurrentLang();

        // 1) Зареждаме Roles
        var rolesData = await _db.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Select(ur => new
            {
                ur.RoleId,
                RoleName = ur.Role.Translations
                    .Where(t => t.Language == lang)
                    .Select(t => t.Name)
                    .FirstOrDefault()
            })
            .ToListAsync();
        var roles = rolesData.Select(r => r.RoleName).ToList();

        // 2) Зареждаме Permissions през Roles
        var roleIds = rolesData.Select(r => r.RoleId).ToList();
        var permissions = await _db.RolePermissions
            .Where(rp => roleIds.Contains(rp.RoleId))
            .Select(rp => lang == "bg" ? rp.Permission.NameBg : rp.Permission.NameEn)
            .Distinct()
            .ToListAsync();

        // 3) Правим JSON масиви
        var rolesJson = System.Text.Json.JsonSerializer.Serialize(roles);
        var permissionsJson = System.Text.Json.JsonSerializer.Serialize(permissions);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("username", user.Username),
            new Claim("email", user.Email),

            // Новите claim-ове
            new Claim("roles", rolesJson),
            new Claim("permissions", permissionsJson)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<string?> LoginAsync(LoginDto dto)
    {
        var response = await Login(dto.Email, dto.Password);
        return response?.Token;
    }

    public async Task<bool> RegisterAsync(RegisterDto dto)
    {
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return true;
    }
}
