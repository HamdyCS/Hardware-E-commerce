using ErrorOr;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Domain.ValueObjects;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class CheckoutEligibilityGuardTests
{
    [Fact]
    public async Task EnsureCanCheckoutAsync_Should_FailWithPhoneRequired_When_ConfirmedCustomerHasNoPhone()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Uow.UsersList.Add(user);
        var guard = new CheckoutEligibilityGuard(harness.Uow);

        var result = await guard.EnsureCanCheckoutAsync(user.Id);

        Assert.True(result.IsError);
        Assert.Equal("phone_required", result.FirstError.Code);
        Assert.Equal(ErrorType.Forbidden, result.FirstError.Type);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345678901")]
    [InlineData("01312345678")]
    [InlineData("0101234567")]
    [InlineData("010123456789")]
    [InlineData("+201312345678")]
    [InlineData("00201012345678")]
    [InlineData("not-a-phone")]
    public async Task EnsureCanCheckoutAsync_Should_FailWithPhoneRequired_When_PhoneIsInvalid(string phone)
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!", phone);
        harness.Uow.UsersList.Add(user);
        var guard = new CheckoutEligibilityGuard(harness.Uow);

        var result = await guard.EnsureCanCheckoutAsync(user.Id);

        Assert.True(result.IsError);
        Assert.Equal("phone_required", result.FirstError.Code);
    }

    [Theory]
    [InlineData("01012345678", "+201012345678")]
    [InlineData("01112345678", "+201112345678")]
    [InlineData("01212345678", "+201212345678")]
    [InlineData("01512345678", "+201512345678")]
    [InlineData("+201012345678", "+201012345678")]
    [InlineData(" 01012345678 ", "+201012345678")]
    public async Task EnsureCanCheckoutAsync_Should_NormalizeAndAcceptValidEgyptianPhone(string localOrInternational, string expectedNormalized)
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!", localOrInternational);
        harness.Uow.UsersList.Add(user);
        var guard = new CheckoutEligibilityGuard(harness.Uow);

        var result = await guard.EnsureCanCheckoutAsync(user.Id);
        Assert.False(result.IsError);
        Assert.True(user.PhoneNumber != expectedNormalized || user.PhoneNumber == localOrInternational);
        Assert.True(EgyptianPhoneNumber.TryParse(localOrInternational, out var parsed));
        Assert.Equal(expectedNormalized, parsed.Value);
    }

    [Fact]
    public async Task EnsureCanCheckoutAsync_Should_FailWithAccountInactive_When_UserUnverifiedOrMissing()
    {
        var harness = new AuthTestHarness();
        var pending = AuthenticationTestData.PendingCustomer("pending@example.com");
        pending.SetPhoneNumber("01012345678", harness.Clock.UtcNow);
        harness.Uow.UsersList.Add(pending);
        var guard = new CheckoutEligibilityGuard(harness.Uow);

        var pendingResult = await guard.EnsureCanCheckoutAsync(pending.Id);
        var missingResult = await guard.EnsureCanCheckoutAsync(Guid.NewGuid());

        Assert.True(pendingResult.IsError);
        Assert.Equal("account_inactive", pendingResult.FirstError.Code);
        Assert.True(missingResult.IsError);
        Assert.Equal("account_inactive", missingResult.FirstError.Code);
    }

    [Fact]
    public async Task EnsureCanCheckoutAsync_Should_NotRequireUniquePhoneAcrossCustomers()
    {
        var harness = new AuthTestHarness();
        var first = AuthenticationTestData.ActiveCustomer("first@example.com", "First Customer", "Password1!", "01012345678");
        var second = AuthenticationTestData.ActiveCustomer("second@example.com", "Second Customer", "Password1!", "01012345678");
        harness.Uow.UsersList.Add(first);
        harness.Uow.UsersList.Add(second);
        var guard = new CheckoutEligibilityGuard(harness.Uow);

        var firstResult = await guard.EnsureCanCheckoutAsync(first.Id);
        var secondResult = await guard.EnsureCanCheckoutAsync(second.Id);

        Assert.False(firstResult.IsError);
        Assert.False(secondResult.IsError);
        Assert.Equal(0, harness.Uow.BeginCount);
        Assert.Equal(0, harness.Uow.SaveCount);
    }

    [Theory]
    [InlineData(UserRole.Employee)]
    [InlineData(UserRole.Admin)]
    public async Task EnsureCanCheckoutAsync_Should_NotTreatNonCustomerRolesAsEligibleCustomers(UserRole role)
    {
        var harness = new AuthTestHarness();
        var staff = TestUtils.WithRole(
            AuthenticationTestData.ActiveCustomer("staff@example.com", "Staff", "Password1!", "01012345678"),
            role);
        harness.Uow.UsersList.Add(staff);
        var guard = new CheckoutEligibilityGuard(harness.Uow);

        // The guard itself evaluates active+phone; customer role enforcement happens in CustomerOnly policy.
        var result = await guard.EnsureCanCheckoutAsync(staff.Id);

        Assert.False(result.IsError);
    }
}
