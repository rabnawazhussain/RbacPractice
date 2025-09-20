namespace RbacPractice.Api.Domain
{
    public class DeviceAccess
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string DeviceId { get; set; } = string.Empty;
        public string AccessType { get; set; } = string.Empty; // Read, Control, Admin
        public Guid UserId { get; set; }
    }
}
