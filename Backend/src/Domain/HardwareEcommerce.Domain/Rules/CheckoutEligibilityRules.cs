using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.ValueObjects;

namespace HardwareEcommerce.Domain.Rules;

public sealed record CheckoutEligibilityOutcome(bool CanCheckout, string? ReasonCode)
{
    public static CheckoutEligibilityOutcome Eligible() => new(true, null);
    public static CheckoutEligibilityOutcome PhoneRequired() => new(false, CheckoutEligibilityRules.PhoneRequired);
    public static CheckoutEligibilityOutcome AccountInactive() => new(false, CheckoutEligibilityRules.AccountInactive);
}

public static class CheckoutEligibilityRules
{
    public const string PhoneRequired = "phone_required";
    public const string AccountInactive = "account_inactive";

    public static CheckoutEligibilityOutcome Evaluate(User? user)
    {
        if (user is null || !user.EmailConfirmed)
        {
            return CheckoutEligibilityOutcome.AccountInactive();
        }

        if (string.IsNullOrWhiteSpace(user.PhoneNumber) ||
            !EgyptianPhoneNumber.TryParse(user.PhoneNumber, out _))
        {
            return CheckoutEligibilityOutcome.PhoneRequired();
        }

        return CheckoutEligibilityOutcome.Eligible();
    }
}
