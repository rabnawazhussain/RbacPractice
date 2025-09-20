using Microsoft.AspNetCore.Authorization;

namespace RbacPractice.Api.Authorization
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class RequireRoleAttribute : AuthorizeAttribute, IAuthorizationRequirement
    {
        public string Role { get; }
        public RequireRoleAttribute(string role) { Role = role; Policy = $"Role:{role}"; }
    }
}
