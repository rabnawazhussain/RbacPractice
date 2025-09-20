namespace RbacPractice.Api.Data
{
    public class SystemPermissions
    {
        public const string USERS_READ = "users:read";
        public const string USERS_CREATE = "users:create";
        public const string DEVICES_READ = "devices:read";
        public const string DEVICES_CREATE = "devices:create";
        public const string DEVICES_UPDATE = "devices:update";
        public const string DEVICES_DELETE = "devices:delete";
        public const string DEVICES_CONTROL = "devices:control";
        public const string DEVICES_CONFIGURE = "devices:configure";
        public static readonly Dictionary<string, List<string>> RolePermissions = new()
        {
           [SystemRoles.SYSTEM_ADMIN] = new()
            {
            USERS_READ, USERS_CREATE, DEVICES_READ, DEVICES_CREATE, DEVICES_CONTROL, DEVICES_CONFIGURE, DEVICES_UPDATE, DEVICES_DELETE
            },
            [SystemRoles.TENANT_OWNER] = new()
            {
            USERS_READ, USERS_CREATE, DEVICES_READ, DEVICES_CREATE, DEVICES_CONTROL, DEVICES_CONFIGURE
            },
            [SystemRoles.TENANT_ADMIN] = new()
            {
                USERS_READ, USERS_CREATE, DEVICES_READ, DEVICES_CREATE, DEVICES_CONTROL, DEVICES_CONFIGURE
            },
            [SystemRoles.FARM_MANAGER] = new()
            {
                DEVICES_READ, DEVICES_CREATE, DEVICES_CONTROL, DEVICES_CONFIGURE
            },
            [SystemRoles.TECHNICIAN] = new()
            { 
                DEVICES_READ, DEVICES_UPDATE, DEVICES_CONFIGURE
            },
            [SystemRoles.OPERATOR] = new()
            {
            DEVICES_READ, DEVICES_CONTROL
            },
            [SystemRoles.VIEWER] = new()
            {
            DEVICES_READ
            }
         };
    }
}
