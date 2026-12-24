using Microsoft.AspNetCore.Identity;

namespace HardwareEcommerce.Application.Features.Authentication.Common;

public sealed record UserDto(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    string? PhoneNumber,
    bool HasPhoneNumber,
    IReadOnlyList<string> AuthMethods,
    DateTimeOffset CreatedAt);

public static class UserDtoMapper
{
    public static UserDto ToDto(Domain.Entities.User user, IEnumerable<UserLoginInfo>? logins = null)
    {
        var methods = new List<string>();
        if (!string.IsNullOrEmpty(user.PasswordHash))
        {
            methods.Add("email");
        }

        if (logins is not null && logins.Any(l => string.Equals(l.LoginProvider, "Google", StringComparison.OrdinalIgnoreCase)))
        {
            methods.Add("google");
        }

        var hasPhone = !string.IsNullOrWhiteSpace(user.PhoneNumber) &&
                       Domain.ValueObjects.EgyptianPhoneNumber.TryParse(user.PhoneNumber, out _);

        return new UserDto(
            user.Id,
            user.FullName,
            user.Email ?? string.Empty,
            user.Role.ToString(),
            user.PhoneNumber,
            hasPhone,
            methods,
            user.CreatedAt);
    }
}
