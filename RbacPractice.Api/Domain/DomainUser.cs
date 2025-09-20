namespace RbacPractice.Api.Domain
{
    public class DomainUser
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string IdentityId { get; set; } = string.Empty; // FK to AspNetUsers.Id
        public Guid TenantId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
