using FluentValidation.TestHelper;
using HardwareEcommerce.Application.Features.Authentication.Commands.RegisterCustomer;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class RegisterCustomerValidatorTests
{
    private readonly RegisterCustomerValidator _validator =
        new(Options.Create(AuthenticationTestData.DefaultOptions()));

    [Theory]
    [InlineData("", "customer@example.com", "Password1!", "fullName")]
    [InlineData("   ", "customer@example.com", "Password1!", "fullName")]
    [InlineData(null, "customer@example.com", "Password1!", "fullName")]
    public async Task Validate_Should_ReturnFullNameError_When_FullNameMissingOrWhitespace(
        string? fullName, string email, string password, string expectedField)
    {
        var result = await _validator.TestValidateAsync(new RegisterCustomerCommand(fullName!, email, password));

        result.ShouldHaveValidationErrorFor(expectedField);
    }

    [Fact]
    public async Task Validate_Should_ReturnFullNameError_When_FullNameExceeds200Characters()
    {
        var result = await _validator.TestValidateAsync(
            new RegisterCustomerCommand(new string('a', 201), "customer@example.com", "Password1!"));

        result.ShouldHaveValidationErrorFor("fullName")
            .WithErrorCode("validation_failed");
    }

    [Theory]
    [InlineData(null, "email")]
    [InlineData("", "email")]
    [InlineData("not-an-email", "email")]
    [InlineData("customer@", "email")]
    [InlineData("customer @example.com", "email")]
    public async Task Validate_Should_ReturnEmailError_When_EmailMalformedOrMissing(string? email, string expectedField)
    {
        var result = await _validator.TestValidateAsync(new RegisterCustomerCommand("Mona Hassan", email!, "Password1!"));

        result.ShouldHaveValidationErrorFor(expectedField);
    }

    [Fact]
    public async Task Validate_Should_ReturnEmailError_When_EmailExceedsMaximumLength()
    {
        var longEmail = new string('a', 310) + "@example.com";
        var result = await _validator.TestValidateAsync(new RegisterCustomerCommand("Mona Hassan", longEmail, "Password1!"));

        result.ShouldHaveValidationErrorFor("email");
    }

    [Theory]
    [InlineData("", "password")]
    [InlineData(null, "password")]
    [InlineData("short7!", "password")]
    [InlineData("1234567", "password")]
    public async Task Validate_Should_ReturnPasswordError_When_PasswordShorterThan8OrMissing(string? password, string expectedField)
    {
        var result = await _validator.TestValidateAsync(new RegisterCustomerCommand("Mona Hassan", "customer@example.com", password!));

        result.ShouldHaveValidationErrorFor(expectedField);
    }

    [Fact]
    public async Task Validate_Should_ReturnPasswordError_When_PasswordExceeds128Characters()
    {
        var result = await _validator.TestValidateAsync(
            new RegisterCustomerCommand("Mona Hassan", "customer@example.com", new string('a', 129)));

        result.ShouldHaveValidationErrorFor("password");
    }

    [Theory]
    [InlineData("Mona Hassan", "customer@example.com", "Password1!")]
    [InlineData("Mona Hassan", "CUSTOMER@Example.com", "12345678")]
    [InlineData("Mona Hassan", "customer@example.com", "abcdefghijklmnopqrstuvwxyz0123456789")]
    public async Task Validate_Should_Pass_When_InputsAreValid(string fullName, string email, string password)
    {
        var result = await _validator.TestValidateAsync(new RegisterCustomerCommand(fullName, email, password));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Validate_Should_ReturnAllFieldErrorsAtOnce_When_AllInputsInvalid()
    {
        var result = await _validator.TestValidateAsync(new RegisterCustomerCommand("", "bad", "short"));

        result.ShouldHaveValidationErrorFor("fullName");
        result.ShouldHaveValidationErrorFor("email");
        result.ShouldHaveValidationErrorFor("password");
    }

    [Fact]
    public void RegisterCustomerCommand_Should_Not_ContainPhoneField()
    {
        var properties = typeof(RegisterCustomerCommand).GetProperties().Select(p => p.Name).ToList();

        Assert.DoesNotContain(properties, name => name.Contains("phone", StringComparison.OrdinalIgnoreCase));
    }
}
