using HardwareEcommerce.Domain.Entities;

namespace HardwareEcommerce.Application.Common.Interfaces;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IOtpRepository : IRepository<Otp>
{
    Task<Otp?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Otp?> GetCurrentPendingAsync(Guid userId, Domain.Enums.OtpType type, CancellationToken cancellationToken = default);
    Task<Otp?> GetLatestAsync(Guid userId, Domain.Enums.OtpType type, CancellationToken cancellationToken = default);
    Task<List<Otp>> GetPendingAsync(Guid userId, Domain.Enums.OtpType type, CancellationToken cancellationToken = default);
    Task<List<Otp>> GetAllPendingAsync(Guid userId, CancellationToken cancellationToken = default);
}

public interface IUserSessionRepository : IRepository<UserSession>
{
    Task<UserSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<UserSession>> GetActiveByUserIdAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken = default);
}

public interface ISessionRefreshTokenRepository : IRepository<SessionRefreshToken>
{
    Task<SessionRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task<List<SessionRefreshToken>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default);
}

public interface IAuthenticationEventRepository : IRepository<AuthenticationEvent>
{
}

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IOtpRepository Otps { get; }
    IUserSessionRepository UserSessions { get; }
    ISessionRefreshTokenRepository SessionRefreshTokens { get; }
    IAuthenticationEventRepository AuthenticationEvents { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
