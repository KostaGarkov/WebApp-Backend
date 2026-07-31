using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<RoleTranslation> RoleTranslations => Set<RoleTranslation>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Намира всички Configuration файлове
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(Infrastructure.Persistence.Configurations.UserConfiguration).Assembly);
        }
    }
}
