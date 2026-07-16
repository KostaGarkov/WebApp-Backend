using Application.DTOs.Roles;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Services.Roles
{
    public class RoleService : Application.Services.Roles.IRoleService
    {
        private readonly AppDbContext _context;
        private readonly ITranslationService _tr;

        public RoleService(AppDbContext context, ITranslationService tr)
        {
            _context = context;
            _tr = tr;
        }

        public async Task<RoleDto> CreateAsync(RoleCreateDto dto)
        {
            var role = new Role();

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

        public async Task<RoleDto> UpdateAsync(int id, RoleCreateDto dto)
        {
            var role = await _context.Roles
                .Include(r => r.Translations)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
                throw new Exception(_tr.T("roleNotFound"));

            // Изчистваме старите преводи
            role.Translations.Clear();

            // Добавяме новите
            foreach (var t in dto.Translations)
            {
                role.Translations.Add(new RoleTranslation
                {
                    Language = t.Language,
                    Name = t.Name
                });
            }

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

        public async Task<bool> DeleteAsync(int id)
        {
            var role = await _context.Roles
                .Include(r => r.Translations)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
                return false;

            _context.RoleTranslations.RemoveRange(role.Translations);
            _context.Roles.Remove(role);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
