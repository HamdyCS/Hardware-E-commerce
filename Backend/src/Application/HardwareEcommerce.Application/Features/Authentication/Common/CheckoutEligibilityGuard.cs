using ErrorOr;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Domain.Rules;

namespace HardwareEcommerce.Application.Features.Authentication.Common;

public sealed class CheckoutEligibilityGuard(IUnitOfWork unitOfWork) : ICheckoutEligibilityGuard
{
    public async Task<ErrorOr<Success>> EnsureCanCheckoutAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByIdAsync(customerId, cancellationToken);
        if (user is null)
        {
            return AuthErrors.AccountInactive();
        }

        var outcome = CheckoutEligibilityRules.Evaluate(user);
        if (outcome.CanCheckout)
        {
            return Result.Success;
        }

        return outcome.ReasonCode == CheckoutEligibilityRules.PhoneRequired
            ? AuthErrors.PhoneRequired()
            : AuthErrors.AccountInactive();
    }
}
