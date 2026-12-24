using FluentValidation.TestHelper;
using HardwareEcommerce.Application.Features.Authentication.Commands.ResetPassword;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class ResetPasswordValidatorTests
{
    private readonly ResetPasswordValidator _validator =
        new(Options.Create(AuthenticationTestData.DefaultOptions()));

    [Theory]
    [InlineData(null, "123456", "NewPassword1!", "email")]
    [InlineData("bad-email", "123456", "NewPassword1!", "email")]
    [InlineData("customer@example.com", null, "NewPassword1!", "code")]
    [InlineData("customer@example.com", "12345", "NewPassword1!", "code")]
    [InlineData("customer@example.com", "1234567", "NewPassword1!", "code")]
    [InlineData("customer@example.com", "12ab56", "NewPassword1!", "code")]
    [InlineData("customer@example.com", "123456", "", "newPassword")]
    [InlineData("customer@example.com", "123456", "short7!", "newPassword")]
    [InlineData("customer@example.com", "123456", null, "newPassword")]
    public async Task Validate_Should_ReturnFieldError_When_InputInvalid(
        string? email, string? code, string? password, string expectedField)
    {
        var result = await _validator.TestValidateAsync(new ResetPasswordCommand(email!, code!, password!));

        result.ShouldHaveValidationErrorFor(expectedField);
    }

    [Fact]
    public async Task Validate_Should_ReturnPasswordError_When_NewPasswordExceeds128Characters()
    {
        var result = await _validator.TestValidateAsync(
            new ResetPasswordCommand("customer@example.com", "123456", new string('a', 129)));

        result.ShouldHaveValidationErrorFor("newPassword");
    }

    [Theory]
    [InlineData("customer@example.com", "123456", "12345678")]
    [InlineData("Customer@Example.com", "000000", "NewPassword1!")]
    public async Task Validate_Should_Pass_When_InputValid(string email, string code, string password)
    {
        var result = await _validator.TestValidateAsync(new ResetPasswordCommand(email, code, password));

        result.ShouldNotHaveAnyValidationErrors();
    }
}
