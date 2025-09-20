using Microsoft.AspNetCore.Authorization;

namespace RbacPractice.Api.Authorization
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class RequireDeviceAccessAttribute : AuthorizeAttribute, IAuthorizationRequirement
    {
        public string MinimumAccess { get; }
        public RequireDeviceAccessAttribute(string minimumAccess = "Read") { MinimumAccess = minimumAccess; }
    }
}
