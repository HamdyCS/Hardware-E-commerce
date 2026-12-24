using HardwareEcommerce.Domain.Entities;

namespace HardwareEcommerce.Application.Abstractions;

public sealed record AccessTokenResult(string Token, DateTimeOffset ExpiresAt);
public sealed record ValidatedAccessToken(Guid UserId, Guid SessionId, string AuthenticationMethod, DateTimeOffset ExpiresAt);

public interface IJwtTokenService
{
    AccessTokenResult CreateAccessToken(Guid userId, Guid sessionId, Domain.Enums.AuthenticationMethod method, DateTimeOffset now);
    ValidatedAccessToken? ValidateAccessToken(string token);
}
