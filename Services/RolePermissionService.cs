using Application.DTOs.Permissions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Services
{
    public class RolePermissionService
    {
        private readonly AppDbContext _db;

        public RolePermissionService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<int>> GetPermissionsAsync(int roleId)
        {
            return await _db.RolePermissions
                .Where(x => x.RoleId == roleId)
                .Select(x => x.PermissionId)
                .ToListAsync();
        }

        public async Task<bool> UpdatePermissionsAsync(int roleId, List<int> permissionIds)
        {
            // 1) Изтриваме старите
            var old = _db.RolePermissions.Where(x => x.RoleId == roleId);
            _db.RolePermissions.RemoveRange(old);

            // 2) Добавяме новите
            var newItems = permissionIds.Select(pid => new RolePermission
            {
                RoleId = roleId,
                PermissionId = pid
            });

            await _db.RolePermissions.AddRangeAsync(newItems);

            // 3) Записваме
            await _db.SaveChangesAsync();
            return true;
        }
    }
}