using FluentValidation.TestHelper;
using HardwareEcommerce.Application.Features.Authentication.Commands.RequestPasswordReset;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class RequestPasswordResetValidatorTests
{
    private readonly RequestPasswordResetValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("customer@")]
    [InlineData("customer @example.com")]
    public async Task Validate_Should_ReturnEmailError_When_EmailInvalidOrMissing(string? email)
    {
        var result = await _validator.TestValidateAsync(new RequestPasswordResetCommand(email!));

        result.ShouldHaveValidationErrorFor("email");
    }

    [Theory]
    [InlineData("customer@example.com")]
    [InlineData("Customer@Example.com")]
    public async Task Validate_Should_Pass_When_EmailValid(string email)
    {
        var result = await _validator.TestValidateAsync(new RequestPasswordResetCommand(email));

        result.ShouldNotHaveAnyValidationErrors();
    }
}
