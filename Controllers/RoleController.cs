using Application.DTOs.Roles;
using Application.Services.Roles;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // POST api/role
        [HttpPost]
        public async Task<IActionResult> Create(RoleCreateDto dto)
        {
            var created = await _roleService.CreateAsync(dto);
            return Ok(created);
        }

        // GET api/role
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllAsync();
            return Ok(roles);
        }
    }
}
