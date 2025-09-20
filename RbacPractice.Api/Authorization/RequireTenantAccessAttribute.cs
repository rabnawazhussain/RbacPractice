using Microsoft.AspNetCore.Authorization;

namespace RbacPractice.Api.Authorization
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class RequireTenantAccessAttribute : AuthorizeAttribute, IAuthorizationRequirement { }
}
