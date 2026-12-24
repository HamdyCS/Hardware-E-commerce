using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Infrastructure.Identity;

public sealed class MaxLengthPasswordValidator(IOptions<AuthSecurityOptions> options) : IPasswordValidator<User>
{
    public Task<IdentityResult> ValidateAsync(UserManager<User> manager, User user, string? password)
    {
        var max = options.Value.PasswordMaxLength;
        if (password is not null && password.Length > max)
        {
            return Task.FromResult(IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordTooLong",
                Description = $"Password must be {max} characters or fewer."
            }));
        }

        return Task.FromResult(IdentityResult.Success);
    }
}

public sealed class AuthIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email) => new()
    {
        Code = "DuplicateEmail",
        Description = "An account with this email address already exists."
    };

    public override IdentityError DuplicateUserName(string userName) => new()
    {
        Code = "DuplicateUserName",
        Description = "An account with this email address already exists."
    };

}

public static class IdentitySetup
{
    public static IServiceCollection AddInfrastructureIdentity(this IServiceCollection services, IConfiguration configuration)
    {
        var authOptions = configuration.GetSection(AuthSecurityOptions.SectionName).Get<AuthSecurityOptions>() ?? new AuthSecurityOptions();

        services.AddIdentityCore<User>(options =>
            {
                options.Password.RequiredLength = authOptions.PasswordMinLength;
                options.Password.RequiredUniqueChars = 1;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.AllowedForNewUsers = false;
                options.Lockout.MaxFailedAccessAttempts = int.MaxValue;
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;
                options.Stores.MaxLengthForKeys = 128;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddPasswordValidator<MaxLengthPasswordValidator>()
            .AddErrorDescriber<AuthIdentityErrorDescriber>();

        services.AddScoped<IPasswordValidator<User>, MaxLengthPasswordValidator>();
        return services;
    }
}
