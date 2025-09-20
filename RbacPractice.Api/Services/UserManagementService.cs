using Microsoft.EntityFrameworkCore;
using RbacPractice.Api.Data;
using RbacPractice.Api.Domain;
using RbacPractice.Api.Dtos;

namespace RbacPractice.Api.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly ApplicationDbContext _db;

        public UserManagementService(ApplicationDbContext db) => _db = db;
       
        public async Task<UserWithRolesDto?> GetUserWithRolesAndPermissionsAsync(UserId userId)
        {
            var user = await _db.DomainUsers.FirstOrDefaultAsync(u => u.Id == userId.Value);
            if (user == null) return null;


            var roleIds = await _db.UserRoleAssignments.Where(ur => ur.UserId == user.Id).Select(ur => ur.RoleId).ToListAsync();
            var roles = await _db.Roles.Where(r => roleIds.Contains(r.Id)).Select(r => r.Name).ToListAsync();


            var permissions = await (from rp in _db.RolePermissions
                                     join p in _db.Permissions on rp.PermissionId equals p.Id
                                     where roleIds.Contains(rp.RoleId)
                                     select p.Name).Distinct().ToListAsync();


            return new UserWithRolesDto(user.Id, user.TenantId, user.Email, user.FirstName, user.LastName, roles, permissions);
        }

        public async Task<List<DeviceAccessDto>> GetUserDeviceAccessAsync(UserId userId)
        {
            var list = await _db.DeviceAccesses.Where(d => d.UserId == userId.Value)
            .Select(d => new DeviceAccessDto(d.DeviceId, d.AccessType)).ToListAsync();
            return list;
        }
    }
}
