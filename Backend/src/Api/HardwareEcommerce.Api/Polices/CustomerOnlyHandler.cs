using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace HardwareEcommerce.Api.Polices;

public sealed class CustomerOnlyRequirement : IAuthorizationRequirement;

public sealed class CustomerOnlyHandler(SessionStatusValidator sessionValidator)
    : AuthorizationHandler<CustomerOnlyRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CustomerOnlyRequirement requirement)
    {
        var principal = context.User;
        if (principal.Identity?.IsAuthenticated != true)
        {
            return;
        }

        if (!string.Equals(principal.FindFirstValue("typ"), "access", StringComparison.Ordinal))
        {
            return;
        }

        if (!Guid.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var userId) ||
            !Guid.TryParse(principal.FindFirstValue("sid"), out var sessionId))
        {
            return;
        }

        var user = await sessionValidator.ValidateAsync(userId, sessionId);
        if (user is null || user.Role != UserRole.Customer || !user.EmailConfirmed)
        {
            return;
        }

        context.Succeed(requirement);
    }
}
