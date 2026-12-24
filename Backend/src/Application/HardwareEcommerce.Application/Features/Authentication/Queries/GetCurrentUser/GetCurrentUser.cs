using ErrorOr;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HardwareEcommerce.Application.Features.Authentication.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery(Guid UserId, Guid SessionId) : IRequest<ErrorOr<UserDto>>;

public sealed class GetCurrentUserHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    IClock clock) : IRequestHandler<GetCurrentUserQuery, ErrorOr<UserDto>>
{
    public async Task<ErrorOr<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var session = await unitOfWork.UserSessions.GetByIdAsync(request.SessionId, cancellationToken);
        if (session is null || session.UserId != request.UserId || !session.IsActive(clock.UtcNow))
        {
            return AuthErrors.SessionInvalid();
        }

        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null || !user.EmailConfirmed)
        {
            return AuthErrors.SessionInvalid();
        }

        var logins = await userManager.GetLoginsAsync(user) ?? [];
        return UserDtoMapper.ToDto(user, logins);
    }
}
