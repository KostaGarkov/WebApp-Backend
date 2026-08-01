using Application.DTOs.Permissions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Services
{
    public class PermissionService
    {
        private readonly AppDbContext _context;
        private readonly ITranslationService _tr;

        public PermissionService(AppDbContext context, ITranslationService tr)
        {
            _context = context;
            _tr = tr;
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
                    DescriptionBg = p.DescriptionBg ?? "",
                    DescriptionEn = p.DescriptionEn ?? ""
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
                    DescriptionBg = p.DescriptionBg ?? "",
                    DescriptionEn = p.DescriptionEn ?? ""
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
            var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Id == id) ?? throw new Exception(_tr.T("permissionNotFound"));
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
            var permissions = await GetAllPermissionsAsync();
            var flat = permissions.Select(x => new PermissionTreeDto
            {
                Id = x.Id,
                Key = x.Key,
                NameBg = x.NameBg,
                NameEn = x.NameEn,
                ElementTypeId = x.ElementTypeId,
                StateId = x.StateId,
                ParentId = x.ParentId,
                Order = x.Order,
                Children = new List<PermissionTreeDto>()
            }).ToList();

            var tree = BuildTree(flat);
            CalculateParentCounts(tree);

            return tree;
        }

        private List<PermissionTreeDto> BuildTree(List<PermissionTreeDto> flat)
        {
            var lookup = flat.ToDictionary(p => p.Id);
            var roots = new List<PermissionTreeDto>();

            foreach (var dto in flat)
            {
                if (dto.ParentId is null)
                {
                    roots.Add(dto);
                }
                else if (lookup.TryGetValue(dto.ParentId.Value, out var parent))
                {
                    parent.Children.Add(dto);
                }
            }

            return roots;
        }

        private PermissionTreeDto ToDto(Permission p)
        {
            return new PermissionTreeDto
            {
                Id = p.Id,
                Key = p.Key,

                ElementTypeId = p.ElementTypeId,
                ElementTypeNameBg = p.ElementType?.NameBg,
                ElementTypeNameEn = p.ElementType?.NameEn,

                StateId = p.StateId,
                StateNameBg = p.State?.NameBg,
                StateNameEn = p.State?.NameEn,

                ParentId = p.ParentId,
                Order = p.Order,

                NameBg = p.NameBg,
                NameEn = p.NameEn,

                DescriptionBg = p.DescriptionBg,
                DescriptionEn = p.DescriptionEn,

                ParentCount = 0,

                Children = new List<PermissionTreeDto>()
            };
        }

        public async Task<List<Permission>> GetAllPermissionsAsync()
        {
            return await _context.Permissions
                .Include(p => p.ElementType)
                .Include(p => p.State)
                .Include(p => p.Children)
                .ToListAsync();
        }

        public async Task<List<PermissionTreeDto>> GetAllPermissionDtosAsync()
        {
            var permissions = await GetAllPermissionsAsync();

            return permissions
                .Select(p => ToDto(p))
                .ToList();
        }

        private void CalculateParentCounts(List<PermissionTreeDto> roots)
        {
            void Traverse(PermissionTreeDto node, int depth)
            {
                node.ParentCount = depth;

                foreach (var child in node.Children)
                {
                    Traverse(child, depth + 1);
                }
            }

            foreach (var root in roots)
            {
                Traverse(root, 0);
            }
        }

        public async Task<List<PermissionTreeDto>> GetPermissionTreeAsync()
        {
            // 1) Взимаме плоския списък DTO-та
            var flat = await GetAllPermissionDtosAsync();

            // 2) Строим дървото
            var tree = BuildTree(flat);

            // 3) Изчисляваме ParentCount за всеки елемент
            CalculateParentCounts(tree);

            // 4) Връщаме готовото дърво
            return tree;
        }
    }
}
