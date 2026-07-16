using Application.DTOs.Roles;
using Application.Services.Roles;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly ITranslationService _tr;

        public RoleController(IRoleService roleService, ITranslationService tr)
        {
            _roleService = roleService;
            _tr = tr;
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

        // PUT api/role/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RoleCreateDto dto)
        {
            var updated = await _roleService.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _roleService.DeleteAsync(id);

            if (!result)
                return NotFound(new { message = _tr.T("dataNotFound") });

            return Ok(new { message = _tr.T("dataDeleted") });
        }

    }
}
