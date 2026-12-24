using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Domain.Entities;

namespace HardwareEcommerce.Infrastructure.Authentication;

public sealed class SessionStatusValidator(IUnitOfWork unitOfWork, IClock clock)
{
    public async Task<User?> ValidateAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await unitOfWork.UserSessions.GetByIdAsync(sessionId, cancellationToken);
        if (session is null || session.UserId != userId || !session.IsActive(clock.UtcNow))
        {
            return null;
        }

        var user = await unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.EmailConfirmed)
        {
            return null;
        }

        return user;
    }
}
