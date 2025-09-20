using Microsoft.AspNetCore.Authorization;

namespace RbacPractice.Api.Authorization
{
    public class DeviceAccessAuthorizationHandler : AuthorizationHandler<RequireDeviceAccessAttribute>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RequireDeviceAccessAttribute requirement)
        {
            if (context.Resource is Microsoft.AspNetCore.Http.HttpContext httpContext)
            {
                var deviceId = httpContext.Request.RouteValues["deviceId"]?.ToString();
                if (string.IsNullOrEmpty(deviceId)) return Task.CompletedTask;


                var deviceClaims = context.User.FindAll("device_access");
                foreach (var c in deviceClaims)
                {
                    var parts = c.Value.Split(':');
                    if (parts.Length == 2 && parts[0] == deviceId)
                    {
                        // simple string compare for access level
                        if (string.Compare(parts[1], requirement.MinimumAccess, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            context.Succeed(requirement);
                            return Task.CompletedTask;
                        }
                    }
                }
            }
            return Task.CompletedTask;
        }
    }
}
