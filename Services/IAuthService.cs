using Application.DTOs.Users;

namespace WebApp.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> Login(string email, string password);
        Task<string?> LoginAsync(LoginDto dto);
        Task<bool> RegisterAsync(RegisterDto dto);
    }

}
