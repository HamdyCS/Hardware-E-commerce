using FluentValidation.TestHelper;
using HardwareEcommerce.Application.Features.Authentication.Commands.VerifyEmailSignInToken;
using HardwareEcommerce.Application.Features.Authentication.Commands.VerifyRegistrationEmail;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class VerifyEmailSignInTokenValidatorTests
{
    private readonly VerifyEmailSignInTokenValidator _validator = new();

    [Theory]
    [InlineData("", "123456", "email")]
    [InlineData("bad-email", "123456", "email")]
    [InlineData("customer@example.com", "12345", "code")]
    [InlineData("customer@example.com", "1234567", "code")]
    [InlineData("customer@example.com", "abcdef", "code")]
    [InlineData("customer@example.com", "", "code")]
    [InlineData("customer@example.com", null, "code")]
    public async Task Validate_Should_ReturnFieldError_When_InputInvalid(
        string email, string? code, string expectedField)
    {
        var result = await _validator.TestValidateAsync(new VerifyEmailSignInTokenCommand(email, code!));

        result.ShouldHaveValidationErrorFor(expectedField);
    }

    [Theory]
    [InlineData("customer@example.com", "000000")]
    [InlineData("Customer@Example.com", "654321")]
    public async Task Validate_Should_Pass_When_InputValid(string email, string code)
    {
        var result = await _validator.TestValidateAsync(new VerifyEmailSignInTokenCommand(email, code));

        result.ShouldNotHaveAnyValidationErrors();
    }
}

public sealed class VerifyRegistrationEmailValidatorTests
{
    private readonly VerifyRegistrationEmailValidator _validator = new();

    [Theory]
    [InlineData("bad-email", "123456", "email")]
    [InlineData("customer@example.com", "12ab56", "code")]
    [InlineData("customer@example.com", "12345", "code")]
    public async Task Validate_Should_ReturnFieldError_When_InputInvalid(string email, string code, string expectedField)
    {
        var result = await _validator.TestValidateAsync(new VerifyRegistrationEmailCommand(email, code));

        result.ShouldHaveValidationErrorFor(expectedField);
    }

    [Fact]
    public async Task Validate_Should_Pass_When_InputValid()
    {
        var result = await _validator.TestValidateAsync(
            new VerifyRegistrationEmailCommand("customer@example.com", "042917"));

        result.ShouldNotHaveAnyValidationErrors();
    }
}
