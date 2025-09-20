using RbacPractice.Api.Domain;
using RbacPractice.Api.Dtos;

namespace RbacPractice.Api.Services
{
    public interface IUserManagementService
    {
        Task<UserWithRolesDto?> GetUserWithRolesAndPermissionsAsync(UserId userId);
        Task<List<DeviceAccessDto>> GetUserDeviceAccessAsync(UserId userId);
    }
}
