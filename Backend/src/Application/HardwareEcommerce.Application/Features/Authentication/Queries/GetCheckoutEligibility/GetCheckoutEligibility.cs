using ErrorOr;
using HardwareEcommerce.Application.Abstractions;
using MediatR;

namespace HardwareEcommerce.Application.Features.Authentication.Queries.GetCheckoutEligibility;

public sealed record CheckoutEligibilityResponse(bool CanCheckout, string? Reason);

public sealed record GetCheckoutEligibilityQuery(Guid CustomerId) : IRequest<ErrorOr<CheckoutEligibilityResponse>>;

public sealed class GetCheckoutEligibilityHandler(ICheckoutEligibilityGuard guard)
    : IRequestHandler<GetCheckoutEligibilityQuery, ErrorOr<CheckoutEligibilityResponse>>
{
    public async Task<ErrorOr<CheckoutEligibilityResponse>> Handle(
        GetCheckoutEligibilityQuery request,
        CancellationToken cancellationToken)
    {
        var result = await guard.EnsureCanCheckoutAsync(request.CustomerId, cancellationToken);
        if (!result.IsError)
        {
            return new CheckoutEligibilityResponse(true, null);
        }

        var code = result.FirstError.Code;
        var reason = code is "phone_required" or "account_inactive" ? code : "account_inactive";
        return new CheckoutEligibilityResponse(false, reason);
    }
}
