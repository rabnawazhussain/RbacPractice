using Microsoft.AspNetCore.Authorization;

namespace RbacPractice.Api.Authorization
{
    public class TenantAccessAuthorizationHandler : AuthorizationHandler<RequireTenantAccessAttribute>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RequireTenantAccessAttribute requirement)
        {
            var userTenant = context.User.FindFirst("tenant_id")?.Value;
            if (context.Resource is Microsoft.AspNetCore.Http.HttpContext httpContext)
            {
                var routeTenant = httpContext.Request.RouteValues["tenantId"]?.ToString();
                var headerTenant = httpContext.Request.Headers["X-Tenant-Id"].FirstOrDefault();
                var target = routeTenant ?? headerTenant;
                if (!string.IsNullOrEmpty(target) && userTenant == target) context.Succeed(requirement);
            }
            return Task.CompletedTask;
        }
    }
}
