using Application.DTOs.Roles;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RolePermissionsController : ControllerBase
    {
        private readonly RolePermissionService _service;

        public RolePermissionsController(RolePermissionService service)
        {
            _service = service;
        }

        [HttpGet("{roleId:int}/permissions")]
        public async Task<IActionResult> Get(int roleId)
        {
            var result = await _service.GetPermissionsAsync(roleId);
            return Ok(result);
        }

        [HttpPut("{roleId:int}/permissions")]
        public async Task<IActionResult> Update(int roleId, [FromBody] RolePermissionUpdateDto dto)
        {
            if (roleId != dto.RoleId)
                return BadRequest("RoleId mismatch.");

            var success = await _service.UpdatePermissionsAsync(dto.RoleId, dto.PermissionIds);
            return Ok(success);
        }
    }
}
