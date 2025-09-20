using Microsoft.AspNetCore.Authorization;

namespace RbacPractice.Api.Authorization
{
    public class RequireRoleHandler : AuthorizationHandler<RequireRoleAttribute>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RequireRoleAttribute requirement)
        {
            if (context.User.IsInRole(requirement.Role)) context.Succeed(requirement);
            return Task.CompletedTask;
        }
    }
}
