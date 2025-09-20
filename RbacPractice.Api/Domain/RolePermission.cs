namespace RbacPractice.Api.Domain
{
    public class RolePermission
    {
        public Guid RoleId { get; set; }
        public RoleEntity Role { get; set; } = null!;


        public Guid PermissionId { get; set; }
        public Permission Permission { get; set; } = null!;
    }
}
