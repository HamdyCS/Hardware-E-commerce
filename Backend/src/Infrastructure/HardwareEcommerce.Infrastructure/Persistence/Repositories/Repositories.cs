using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HardwareEcommerce.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(AppDbContext context) : IUserRepository
{
    public Task AddAsync(User entity, CancellationToken cancellationToken = default)
    {
        context.Users.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(User entity) => context.Users.Update(entity);
    public void Remove(User entity) => context.Users.Remove(entity);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
}

public sealed class OtpRepository(AppDbContext context) : IOtpRepository
{
    public async Task AddAsync(Otp entity, CancellationToken cancellationToken = default) =>
        await context.Otps.AddAsync(entity, cancellationToken);

    public void Update(Otp entity) => context.Otps.Update(entity);
    public void Remove(Otp entity) => context.Otps.Remove(entity);

    public Task<Otp?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Otps.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public Task<Otp?> GetCurrentPendingAsync(Guid userId, Domain.Enums.OtpType type, CancellationToken cancellationToken = default) =>
        context.Otps
            .Where(o => o.UserId == userId && o.Type == type && o.Status == Domain.Enums.OtpStatus.Pending)
            .OrderByDescending(o => o.IssuedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Otp?> GetLatestAsync(Guid userId, Domain.Enums.OtpType type, CancellationToken cancellationToken = default) =>
        context.Otps
            .Where(o => o.UserId == userId && o.Type == type)
            .OrderByDescending(o => o.IssuedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Otp>> GetPendingAsync(Guid userId, Domain.Enums.OtpType type, CancellationToken cancellationToken = default) =>
        context.Otps
            .Where(o => o.UserId == userId && o.Type == type && o.Status == Domain.Enums.OtpStatus.Pending)
            .ToListAsync(cancellationToken);

    public Task<List<Otp>> GetAllPendingAsync(Guid userId, CancellationToken cancellationToken = default) =>
        context.Otps
            .Where(o => o.UserId == userId && o.Status == Domain.Enums.OtpStatus.Pending)
            .ToListAsync(cancellationToken);
}

public sealed class UserSessionRepository(AppDbContext context) : IUserSessionRepository
{
    public async Task AddAsync(UserSession entity, CancellationToken cancellationToken = default) =>
        await context.UserSessions.AddAsync(entity, cancellationToken);

    public void Update(UserSession entity) => context.UserSessions.Update(entity);
    public void Remove(UserSession entity) => context.UserSessions.Remove(entity);

    public Task<UserSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.UserSessions.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<List<UserSession>> GetActiveByUserIdAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken = default) =>
        context.UserSessions
            .Where(s => s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > now)
            .ToListAsync(cancellationToken);
}

public sealed class SessionRefreshTokenRepository(AppDbContext context) : ISessionRefreshTokenRepository
{
    public async Task AddAsync(SessionRefreshToken entity, CancellationToken cancellationToken = default) =>
        await context.SessionRefreshTokens.AddAsync(entity, cancellationToken);

    public void Update(SessionRefreshToken entity) => context.SessionRefreshTokens.Update(entity);
    public void Remove(SessionRefreshToken entity) => context.SessionRefreshTokens.Remove(entity);

    public Task<SessionRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        context.SessionRefreshTokens
            .Include(t => t.Session)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public Task<List<SessionRefreshToken>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
        context.SessionRefreshTokens
            .Where(t => t.SessionId == sessionId)
            .ToListAsync(cancellationToken);
}

public sealed class AuthenticationEventRepository(AppDbContext context) : IAuthenticationEventRepository
{
    public async Task AddAsync(AuthenticationEvent entity, CancellationToken cancellationToken = default) =>
        await context.AuthenticationEvents.AddAsync(entity, cancellationToken);

    public void Update(AuthenticationEvent entity) => context.AuthenticationEvents.Update(entity);
    public void Remove(AuthenticationEvent entity) => context.AuthenticationEvents.Remove(entity);
}
