using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using RbacPractice.Api.Domain;

namespace RbacPractice.Api.Data
{
    public class SystemDataSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public SystemDataSeeder(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task SeedAsync()
        {
            await SeedPermissionsAsync();
            await SeedRolesAsync();
            await SeedRolePermissionsAsync();
            await SeedTestUserAsync();
        }

        private async Task SeedPermissionsAsync()
        {
            var perms = new[]
            {
            Permission.Create(SystemPermissions.USERS_READ, "users", "read"),
            Permission.Create(SystemPermissions.USERS_CREATE, "users", "create"),
            Permission.Create(SystemPermissions.DEVICES_READ, "devices", "read"),
            Permission.Create(SystemPermissions.DEVICES_CREATE, "devices", "create"),
            Permission.Create(SystemPermissions.DEVICES_UPDATE, "devices", "update"),
            Permission.Create(SystemPermissions.DEVICES_DELETE, "devices", "delete"),
            Permission.Create(SystemPermissions.DEVICES_CONTROL, "devices", "control"),
            Permission.Create(SystemPermissions.DEVICES_CONFIGURE, "devices", "configure")

            };
            foreach (var perm in perms)
            {
                var exists = await _context.Permissions.FindAsync(perm.Id);
                if (exists == null)
                {
                    _context.Permissions.Add(perm);
                }
            }
            await _context.SaveChangesAsync();
        }

        private async Task SeedRolesAsync()
        {
            var roles = new[]
                {
            new RoleEntity { Name = SystemRoles.SYSTEM_ADMIN, DisplayName = "System Admin", IsSystemRole = true },
            new RoleEntity { Name = SystemRoles.TENANT_OWNER, DisplayName = "Tenant Owner", IsSystemRole = true },
            new RoleEntity { Name = SystemRoles.TENANT_ADMIN, DisplayName = "Tenant Admin", IsSystemRole = true },
            new RoleEntity { Name = SystemRoles.FARM_MANAGER, DisplayName = "Farm Manager", IsSystemRole = true },
            new RoleEntity { Name = SystemRoles.TECHNICIAN, DisplayName = "Technician", IsSystemRole = true },
            new RoleEntity { Name = SystemRoles.OPERATOR, DisplayName = "Operator", IsSystemRole = true },
            new RoleEntity { Name = SystemRoles.VIEWER, DisplayName = "Viewer", IsSystemRole = true },
            };
            foreach (var role in roles)
            {
                var exists = await _context.Roles.FirstOrDefaultAsync(r => r.Name == role.Name);
                if (exists == null)
                {
                    _context.Roles.Add(role);
                }
                await _context.SaveChangesAsync();
            }
        }

        private async Task SeedRolePermissionsAsync()
        {
            var allPerms = await _context.Permissions.ToListAsync();
            var allRoles = await _context.Roles.ToListAsync();

            foreach (var role in allRoles)
            {
                if (SystemPermissions.RolePermissions.TryGetValue(role.Name, out var permNames))
                {
                    foreach (var pn in permNames)
                    {
                        var perm = allPerms.FirstOrDefault(x => x.Name == pn);
                        if (perm == null) continue;
                        if (!await _context.RolePermissions.AnyAsync(rp => rp.RoleId == role.Id && rp.PermissionId == perm.Id))
                        {
                            _context.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = perm.Id });
                        }
                    }
                }
            }
            await _context.SaveChangesAsync();
        }

        private async Task SeedTestUserAsync()
        {
            var email = "alice@practice.local";
            var existing = await _userManager.FindByEmailAsync(email);
            if (existing != null) return;


            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await _userManager.CreateAsync(user, "Password123!");

            // create domain user
            var domainUser = new DomainUser { IdentityId = user.Id, Email = email, FirstName = "Alice", LastName = "Practice", TenantId = Guid.NewGuid() };
            _context.DomainUsers.Add(domainUser);
            await _context.SaveChangesAsync();

            // assign a role in domain
            var role = await _context.Roles.FirstAsync(r => r.Name == SystemRoles.TENANT_OWNER);
            _context.UserRoleAssignments.Add(new UserRoleAssignment { UserId = domainUser.Id, RoleId = role.Id });
            await _context.SaveChangesAsync();

            // Also add identity role (optional) so IsInRole works against AspNetRoles
            var roleManager = _context.GetService<RoleManager<IdentityRole>>();
            if (roleManager != null && !await roleManager.RoleExistsAsync(SystemRoles.TENANT_OWNER))
            {
                await roleManager.CreateAsync(new IdentityRole(SystemRoles.TENANT_OWNER));
            }

            var userManager = _context.GetService<UserManager<IdentityUser>>();
            if (userManager != null)
            {
                await userManager.AddToRoleAsync(user, SystemRoles.TENANT_OWNER);
            }
        }
    }
}
