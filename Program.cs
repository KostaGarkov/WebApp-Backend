using System.Text;
using Application.Interfaces;
using Application.Services;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebApp.Data;
using WebApp.Repositories;
using WebApp.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<Application.Services.Roles.IRoleService, WebApp.Services.Roles.RoleService>();

// Security
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<UserService>();

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var keyString = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Program Jwt:Key is missing in configuration");
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(keyString)
        )
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SupportNonNullableReferenceTypes();
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Translations
var translationsJson = File.ReadAllText("shared/translations.json");
var translations = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(translationsJson) ?? [];
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<Dictionary<string, Dictionary<string, string>>>(translations);
builder.Services.AddSingleton<ITranslationService, TranslationService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowReact");

// Authentication + Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
