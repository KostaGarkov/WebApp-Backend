using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTO;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly Dictionary<string, Dictionary<string, string>> _translations;

        public AuthController(IAuthService auth, Dictionary<string, Dictionary<string, string>> translations)
        {
            _auth = auth;
            _translations = translations;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var lang = Request.Headers["Accept-Language"].ToString();
            if (string.IsNullOrWhiteSpace(lang))
                lang = "en";

            if (!ModelState.IsValid)
                return BadRequest(new { message = T(lang, "invalidEmail") });

            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return Unauthorized(new { message = T(lang, "enterEmailAndPassword") });

            var result = await _auth.Login(request.Email, request.Password);

            if (result == null)
                return Unauthorized(new { message = T(lang, "invalidEmailPassword") });

            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _auth.RegisterAsync(dto);

            if (!result)
                return BadRequest("Registration failed");

            return Ok("User registered");
        }

        private string T(string lang, string key)
        {
            if (!_translations.ContainsKey(lang))
                lang = "en"; // fallback

            if (!_translations[lang].ContainsKey(key))
                return key; // fallback ако липсва превод

            return _translations[lang][key];
        }
    }
}