using Microsoft.AspNetCore.Authorization;

namespace RbacPractice.Api.Authorization
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class RequirePermissionAttribute : AuthorizeAttribute, IAuthorizationRequirement
    {
        public string Permission { get; }
        public RequirePermissionAttribute(string permission)
        {
            Permission = permission;
            Policy = $"Permission:{permission}";
        }
    }
}
