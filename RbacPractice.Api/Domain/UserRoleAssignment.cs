namespace RbacPractice.Api.Domain
{
    public class UserRoleAssignment
    {
        public Guid UserId { get; set; }
        public DomainUser User { get; set; } = null!;


        public Guid RoleId { get; set; }
        public RoleEntity Role { get; set; } = null!;
    }
}
