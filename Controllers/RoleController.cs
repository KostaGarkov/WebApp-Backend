using System.Text.Json;
using Application.DTOs.Roles;
using Application.Services.Roles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApp.Services;
using WebApp.Models;

using FilterItem = WebApp.Models.FilterItem;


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
        public async Task<IActionResult> GetAll(
            [FromQuery] string? filters,
            [FromQuery] string? sortField,
            [FromQuery] string? sortDirection,
            [FromQuery] int page = 0,
            [FromQuery] int pageSize = 20
        )
        {
            var filterList = new List<FilterItem>();

            if (!string.IsNullOrWhiteSpace(filters))
            {
                filterList = JsonSerializer.Deserialize<List<FilterItem>>(filters) ?? [];
            }

            var roles = await _roleService.GetAllAsync();

            // Прилагаш филтрите
            foreach (var f in filterList)
            {
                // Вложени обекти
                if (f.Field == "translations.name")
                {
                    roles = roles
                        .Where(r =>
                            r.Translations.Any(t =>
                                (t.Name ?? "")
                                    .Contains(f.Value ?? "", StringComparison.OrdinalIgnoreCase)
                            )
                        )
                        .ToList();

                    continue;
                }

                // OR логика
                var values = (f.Value ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                if (values.Length > 1)
                {
                    roles = roles.Where(r =>
                    {
                        var prop = typeof(RoleDto).GetProperty(f.Field);
                        if (prop == null) return false;

                        var propValue = prop.GetValue(r)?.ToString() ?? "";

                        return values.Any(v =>
                            propValue.Contains(v, StringComparison.OrdinalIgnoreCase)
                        );
                    }).ToList();

                    continue;
                }

                // AND логика (нормално филтриране)
                var propNormal = typeof(RoleDto).GetProperty(f.Field);
                if (propNormal == null) continue;

                roles = roles.Where(r =>
                {
                    var propValue = propNormal.GetValue(r);
                    if (propValue == null) return false;

                    var str = propValue.ToString() ?? "";

                    return f.Operator switch
                    {
                        "contains" => str.Contains(f.Value ?? "", StringComparison.OrdinalIgnoreCase),
                        "equals" => str.Equals(f.Value ?? "", StringComparison.OrdinalIgnoreCase),
                        "startsWith" => str.StartsWith(f.Value ?? "", StringComparison.OrdinalIgnoreCase),
                        "endsWith" => str.EndsWith(f.Value ?? "", StringComparison.OrdinalIgnoreCase),
                        _ => true
                    };
                }).ToList();
            }


            // Сортиране
            if (!string.IsNullOrWhiteSpace(sortField))
            {
                var prop = typeof(RoleDto).GetProperty(sortField);
                if (prop != null)
                {
                    roles = sortDirection == "desc"
                        ? roles.OrderByDescending(r => prop.GetValue(r)).ToList()
                        : roles.OrderBy(r => prop.GetValue(r)).ToList();
                }
            }

            // Страниране
            var totalCount = roles.Count;

            roles = roles.Skip(page * pageSize).Take(pageSize).ToList();

            return Ok(new
            {
                data = roles,
                totalCount
            });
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
