using System.IdentityModel.Tokens.Jwt;
using System.Text;
using HardwareEcommerce.Application.Common.Options;
using Microsoft.IdentityModel.Tokens;

namespace HardwareEcommerce.Infrastructure.Authentication;

public static class JwtValidationParametersFactory
{
    public static TokenValidationParameters Create(JwtOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.SigningKey) || options.SigningKey.Length < 32)
        {
            throw new InvalidOperationException("JWT signing key must be configured and at least 32 characters.");
        }

        return new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuer = true,
            ValidIssuer = options.Issuer,
            ValidateAudience = true,
            ValidAudience = options.Audience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = JwtRegisteredClaimNames.Sub
        };
    }
}
