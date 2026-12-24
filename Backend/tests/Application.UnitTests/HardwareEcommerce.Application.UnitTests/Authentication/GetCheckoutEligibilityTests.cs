using HardwareEcommerce.Application.Features.Authentication.Queries.GetCheckoutEligibility;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class GetCheckoutEligibilityTests
{
    [Theory]
    [InlineData("01012345678")]
    [InlineData("01112345678")]
    [InlineData("01212345678")]
    [InlineData("01512345678")]
    [InlineData("+201012345678")]
    public async Task Handle_Should_ReturnCanCheckoutTrueWithNullReason_When_ActiveCustomerHasValidPhone(string phone)
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!", phone);
        harness.Uow.UsersList.Add(user);
        var handler = harness.CreateGetCheckoutEligibilityHandler();

        var result = await handler.Handle(new GetCheckoutEligibilityQuery(user.Id), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.True(result.Value.CanCheckout);
        Assert.Null(result.Value.Reason);
        Assert.Equal(0, harness.Uow.BeginCount);
        Assert.Equal(0, harness.Uow.SaveCount);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Audit.Records);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]
    [InlineData("01312345678")]
    public async Task Handle_Should_ReturnPhoneRequiredReason_When_CustomerHasMissingOrInvalidPhone(string? phone)
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!", phone);
        harness.Uow.UsersList.Add(user);
        var handler = harness.CreateGetCheckoutEligibilityHandler();

        var result = await handler.Handle(new GetCheckoutEligibilityQuery(user.Id), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.False(result.Value.CanCheckout);
        Assert.Equal("phone_required", result.Value.Reason);
        Assert.Equal(0, harness.Uow.BeginCount);
        Assert.Equal(0, harness.Uow.SaveCount);
    }

    [Fact]
    public async Task Handle_Should_ReturnAccountInactiveReason_When_CustomerIsUnverifiedOrMissing()
    {
        var harness = new AuthTestHarness();
        var pending = AuthenticationTestData.PendingCustomer("pending@example.com");
        pending.SetPhoneNumber("01012345678", harness.Clock.UtcNow);
        harness.Uow.UsersList.Add(pending);
        var handler = harness.CreateGetCheckoutEligibilityHandler();

        var pendingResult = await handler.Handle(new GetCheckoutEligibilityQuery(pending.Id), CancellationToken.None);
        var missingResult = await handler.Handle(new GetCheckoutEligibilityQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.False(pendingResult.IsError);
        Assert.False(pendingResult.Value.CanCheckout);
        Assert.Equal("account_inactive", pendingResult.Value.Reason);
        Assert.False(missingResult.IsError);
        Assert.False(missingResult.Value.CanCheckout);
        Assert.Equal("account_inactive", missingResult.Value.Reason);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Equal(0, harness.Uow.SaveCount);
    }
}
