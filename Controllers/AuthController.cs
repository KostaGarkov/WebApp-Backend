using Application.DTOs.Users;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTO;
using WebApp.Services;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly ITranslationService _tr;

        public AuthController(IAuthService auth, ITranslationService tr)
        {
            _auth = auth;
            _tr = tr;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = _tr.T("invalidEmail") });

            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return Unauthorized(new { message = _tr.T("enterEmailAndPassword") });

            var result = await _auth.Login(request.Email, request.Password);

            if (result == null)
                return Unauthorized(new { message = _tr.T("invalidEmailPassword") });

            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _auth.RegisterAsync(dto);

            if (!result)
                return BadRequest(_tr.T("registrationFailed"));

            return Ok(_tr.T("userRegistered"));
        }
    }
}
