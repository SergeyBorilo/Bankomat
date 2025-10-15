using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Bankomat.Infrastructure.Authorization;

public class OwnerOnlyHandler(IHttpContextAccessor httpContextAccessor) : AuthorizationHandler<OwnerOnlyRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, OwnerOnlyRequirement requirement)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
        {
            return Task.CompletedTask;
        }

        var httContext = httpContextAccessor.HttpContext;
        var routeAccountID = httContext?.Request.RouteValues["accountId"]?.ToString();

        if (routeAccountID == null)
        {
            return Task.CompletedTask;
        }

        if (userId.Equals(routeAccountID, StringComparison.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}