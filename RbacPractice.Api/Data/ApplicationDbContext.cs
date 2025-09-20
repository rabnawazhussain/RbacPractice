using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RbacPractice.Api.Domain;

namespace RbacPractice.Api.Data
{
    public class ApplicationDbContext :IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<DomainUser> DomainUsers => Set<DomainUser>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RoleEntity> Roles => Set<RoleEntity>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<UserRoleAssignment> UserRoleAssignments => Set<UserRoleAssignment>();
        public DbSet<DeviceAccess> DeviceAccesses => Set<DeviceAccess>();
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<RoleEntity>().HasIndex(r => r.Name).IsUnique();
            builder.Entity<Permission>().HasIndex(p => p.Name).IsUnique();
            builder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });
            builder.Entity<UserRoleAssignment>().HasKey(ur => new { ur.UserId, ur.RoleId });
        }
    }


}
