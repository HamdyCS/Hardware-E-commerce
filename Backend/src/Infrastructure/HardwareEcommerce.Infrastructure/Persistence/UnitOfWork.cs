using HardwareEcommerce.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace HardwareEcommerce.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Users = new Repositories.UserRepository(context);
        Otps = new Repositories.OtpRepository(context);
        UserSessions = new Repositories.UserSessionRepository(context);
        SessionRefreshTokens = new Repositories.SessionRefreshTokenRepository(context);
        AuthenticationEvents = new Repositories.AuthenticationEventRepository(context);
    }

    public IUserRepository Users { get; }
    public IOtpRepository Otps { get; }
    public IUserSessionRepository UserSessions { get; }
    public ISessionRefreshTokenRepository SessionRefreshTokens { get; }
    public IAuthenticationEventRepository AuthenticationEvents { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            return;
        }

        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.CommitAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.RollbackAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
