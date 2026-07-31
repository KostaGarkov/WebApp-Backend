using Application.DTOs.Permissions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Services
{
    public class PermissionService
    {
        private readonly AppDbContext _context;

        public PermissionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PermissionGetDto>> GetAllAsync()
        {
            return await _context.Permissions
                .Select(p => new PermissionGetDto
                {
                    Id = p.Id,
                    Key = p.Key,
                    ElementTypeId = p.ElementTypeId,
                    StateId = p.StateId,
                    ParentId = p.ParentId,
                    Order = p.Order,
                    NameBg = p.NameBg,
                    NameEn = p.NameEn,
                    DescriptionBg = p.DescriptionBg,
                    DescriptionEn = p.DescriptionEn
                })
                .ToListAsync();
        }

        public async Task<PermissionGetDto?> GetByIdAsync(int id)
        {
            return await _context.Permissions
                .Where(p => p.Id == id)
                .Select(p => new PermissionGetDto
                {
                    Id = p.Id,
                    Key = p.Key,
                    ElementTypeId = p.ElementTypeId,
                    StateId = p.StateId,
                    ParentId = p.ParentId,
                    Order = p.Order,
                    NameBg = p.NameBg,
                    NameEn = p.NameEn,
                    DescriptionBg = p.DescriptionBg,
                    DescriptionEn = p.DescriptionEn
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PermissionGetDto> CreateAsync(PermissionCreateDto dto)
        {
            var permission = new Permission
            {
                Key = dto.Key,
                ElementTypeId = dto.ElementTypeId,
                StateId = dto.StateId,
                ParentId = dto.ParentId,
                Order = dto.Order,
                NameBg = dto.NameBg,
                NameEn = dto.NameEn,
                DescriptionBg = dto.DescriptionBg,
                DescriptionEn = dto.DescriptionEn
            };

            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            return new PermissionGetDto
            {
                Id = permission.Id,
                Key = permission.Key,
                ElementTypeId = permission.ElementTypeId,
                StateId = permission.StateId,
                ParentId = permission.ParentId,
                Order = permission.Order,
                NameBg = permission.NameBg,
                NameEn = permission.NameEn,
                DescriptionBg = permission.DescriptionBg,
                DescriptionEn = permission.DescriptionEn
            };
        }

        public async Task<PermissionGetDto> UpdateAsync(int id, PermissionUpdateDto dto)
        {
            var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Id == id);

            if (permission == null)
                throw new Exception("Permission not found");

            permission.ElementTypeId = dto.ElementTypeId;
            permission.StateId = dto.StateId;
            permission.ParentId = dto.ParentId;
            permission.Order = dto.Order;
            permission.NameBg = dto.NameBg;
            permission.NameEn = dto.NameEn;
            permission.DescriptionBg = dto.DescriptionBg;
            permission.DescriptionEn = dto.DescriptionEn;

            await _context.SaveChangesAsync();

            return new PermissionGetDto
            {
                Id = permission.Id,
                Key = permission.Key,
                ElementTypeId = permission.ElementTypeId,
                StateId = permission.StateId,
                ParentId = permission.ParentId,
                Order = permission.Order,
                NameBg = permission.NameBg,
                NameEn = permission.NameEn,
                DescriptionBg = permission.DescriptionBg,
                DescriptionEn = permission.DescriptionEn
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Id == id);

            if (permission == null)
                return false;

            _context.Permissions.Remove(permission);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<PermissionTreeDto>> GetTreeAsync()
        {
            var list = await _context.Permissions
                .OrderBy(x => x.Order)
                .Select(x => new PermissionTreeDto
                {
                    Id = x.Id,
                    Key = x.Key,
                    NameBg = x.NameBg,
                    NameEn = x.NameEn,
                    ElementTypeId = x.ElementTypeId,
                    StateId = x.StateId,
                    ParentId = x.ParentId,
                    Order = x.Order
                })
                .ToListAsync();

            return BuildTree(list);
        }

        private List<PermissionTreeDto> BuildTree(List<PermissionTreeDto> flat)
        {
            var lookup = flat.ToDictionary(x => x.Id);
            var roots = new List<PermissionTreeDto>();

            foreach (var item in flat)
            {
                if (item.ParentId == null)
                {
                    roots.Add(item);
                }
                else
                {
                    lookup[item.ParentId.Value].Children.Add(item);
                }
            }

            return roots;
        }

    }
}
