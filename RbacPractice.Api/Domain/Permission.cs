namespace RbacPractice.Api.Domain
{
    public class Permission
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;


        public static Permission Create(string name, string resource, string action, string? desc = null)
        {
            return new Permission { Name = name, Resource = resource, Action = action };
        }
    }
}
