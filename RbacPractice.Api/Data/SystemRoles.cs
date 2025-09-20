namespace RbacPractice.Api.Data
{
    public class SystemRoles
    {
        public const string TENANT_OWNER = "TenantOwner";
        public const string TENANT_ADMIN = "TenantAdmin";
        public const string FARM_MANAGER = "FarmManager";
        public const string TECHNICIAN = "Technician";
        public const string OPERATOR = "Operator";
        public const string VIEWER = "Viewer";
        public const string SYSTEM_ADMIN = "SystemAdmin";

        public static readonly Dictionary<string, string> RoleDescriptions = new()
            {
            { TENANT_OWNER, "Full control over tenant, users, devices, and billing" },
            { TENANT_ADMIN, "Administrative access to tenant resources" },
            { FARM_MANAGER, "Manage farm operations, devices, and schedules" },
            { TECHNICIAN, "Technical maintenance and device configuration" },
            { OPERATOR, "Day-to-day device operation and monitoring" },
            { VIEWER, "Read-only access to view data and reports" },
            { SYSTEM_ADMIN, "Platform administration across all tenants" }
            };
    }
}
