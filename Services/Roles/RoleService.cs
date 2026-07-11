using Application.DTOs.Roles;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;


namespace WebApp.Services.Roles
{
    public class RoleService : Application.Services.Roles.IRoleService
    {
        private readonly AppDbContext _context;

        public RoleService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RoleDto> CreateAsync(RoleCreateDto dto)
        {
            var role = new Role();

            // Добавяме преводите
            foreach (var t in dto.Translations)
            {
                role.Translations.Add(new RoleTranslation
                {
                    Language = t.Language,
                    Name = t.Name
                });
            }

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return new RoleDto
            {
                Id = role.Id,
                Translations = role.Translations
                    .Select(x => new RoleTranslationDto
                    {
                        Language = x.Language,
                        Name = x.Name
                    })
                    .ToList()
            };
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            return await _context.Roles
                .Include(r => r.Translations)
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    Translations = r.Translations
                        .Select(t => new RoleTranslationDto
                        {
                            Language = t.Language,
                            Name = t.Name
                        })
                        .ToList()
                })
                .ToListAsync();
        }
    }
}
