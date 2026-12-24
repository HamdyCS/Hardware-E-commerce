using FluentValidation.TestHelper;
using HardwareEcommerce.Application.Features.Authentication.Commands.SignInEmailStep1;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class SignInEmailStep1ValidatorTests
{
    private readonly SignInEmailStep1Validator _validator = new();

    [Theory]
    [InlineData(null, "email")]
    [InlineData("", "email")]
    [InlineData("not-an-email", "email")]
    [InlineData("customer@", "email")]
    public async Task Validate_Should_ReturnEmailError_When_EmailMalformedOrMissing(string? email, string expectedField)
    {
        var result = await _validator.TestValidateAsync(new SignInEmailStep1Command(email!, "Password1!"));

        result.ShouldHaveValidationErrorFor(expectedField);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Validate_Should_ReturnPasswordError_When_PasswordMissing(string? password)
    {
        var result = await _validator.TestValidateAsync(new SignInEmailStep1Command("customer@example.com", password!));

        result.ShouldHaveValidationErrorFor("password");
    }

    [Theory]
    [InlineData("customer@example.com", "Password1!")]
    [InlineData("Customer@Example.com", "x")]
    public async Task Validate_Should_Pass_When_EmailAndPasswordPresent(string email, string password)
    {
        var result = await _validator.TestValidateAsync(new SignInEmailStep1Command(email, password));

        result.ShouldNotHaveAnyValidationErrors();
    }
}
