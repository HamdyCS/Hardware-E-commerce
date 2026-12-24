using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;

public sealed class FakeClock : IClock
{
    public DateTimeOffset UtcNow { get; set; } = new(2026, 12, 23, 10, 0, 0, TimeSpan.Zero);
    public void Advance(TimeSpan delta) => UtcNow = UtcNow.Add(delta);
}

public sealed class InMemoryCacheService(FakeClock clock) : ICacheService
{
    private readonly Dictionary<string, (object Value, DateTimeOffset ExpiresAt)> _store = new();
    public bool FailReads { get; set; }
    public bool FailWrites { get; set; }
    public List<string> RemovedKeys { get; } = [];
    public List<string> ReadKeys { get; } = [];

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        ReadKeys.Add(key);
        if (FailReads)
        {
            throw new InvalidOperationException("cache unavailable");
        }

        if (_store.TryGetValue(key, out var entry) && entry.ExpiresAt > clock.UtcNow && entry.Value is T typed)
        {
            return Task.FromResult<T?>(typed);
        }

        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        if (FailWrites)
        {
            throw new InvalidOperationException("cache unavailable");
        }

        if (ttl > TimeSpan.Zero)
        {
            _store[key] = (value!, clock.UtcNow.Add(ttl));
        }

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        _store.Remove(key);
        RemovedKeys.Add(key);
        return Task.CompletedTask;
    }

    public bool ContainsKey(string key) => _store.ContainsKey(key);
    public object? Peek(string key) => _store.TryGetValue(key, out var entry) ? entry.Value : null;
}

public sealed class RecordingEmailSender : IEmailSender
{
    public List<EmailMessage> Messages { get; } = [];
    public bool ShouldFail { get; set; }
    public int FailureCount { get; set; }

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        if (ShouldFail || FailureCount > 0)
        {
            if (FailureCount > 0)
            {
                FailureCount--;
            }

            throw new InvalidOperationException("smtp unavailable");
        }

        Messages.Add(message);
        return Task.CompletedTask;
    }
}

public sealed class RecordingAuditService : IAuthenticationAuditService
{
    public List<AuthenticationAuditRecord> Records { get; } = [];

    public Task RecordAsync(AuthenticationAuditRecord record, CancellationToken cancellationToken = default)
    {
        Records.Add(record);
        return Task.CompletedTask;
    }
}

public sealed class FakeEmailTemplateRenderer : IEmailTemplateRenderer
{
    public RenderedEmail Render(EmailTemplateKind kind, string locale, string? fullName, string? code, int expiryMinutes)
    {
        var text = $"{kind} for {fullName} in {locale}. Code: {code}. Expires in {expiryMinutes} minutes.";
        return new RenderedEmail($"{kind} [{locale}]", $"<p>{text}</p>", text);
    }
}

public sealed class FakeRateLimiter(FakeClock clock) : IRateLimiter
{
    private readonly Dictionary<string, (int Count, DateTimeOffset ResetAt)> _counters = new();
    public bool Fail { get; set; }
    public List<string> IncrementedKeys { get; } = [];
    public List<string> ResetKeys { get; } = [];

    public Task<RateLimitResult> GetAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken = default)
    {
        if (Fail)
        {
            throw new InvalidOperationException("rate limiter unavailable");
        }

        if (!_counters.TryGetValue(key, out var entry) || entry.ResetAt <= clock.UtcNow)
        {
            return Task.FromResult(new RateLimitResult(true, 0, limit, limit, window));
        }

        return Task.FromResult(new RateLimitResult(
            entry.Count < limit,
            entry.Count,
            limit,
            Math.Max(0, limit - entry.Count),
            entry.ResetAt - clock.UtcNow));
    }

    public Task<RateLimitResult> IncrementAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken = default)
    {
        if (Fail)
        {
            throw new InvalidOperationException("rate limiter unavailable");
        }

        IncrementedKeys.Add(key);
        if (!_counters.TryGetValue(key, out var entry) || entry.ResetAt <= clock.UtcNow)
        {
            entry = (0, clock.UtcNow.Add(window));
        }

        entry = (entry.Count + 1, entry.ResetAt);
        _counters[key] = entry;
        return Task.FromResult(new RateLimitResult(
            entry.Count <= limit,
            entry.Count,
            limit,
            Math.Max(0, limit - entry.Count),
            entry.ResetAt - clock.UtcNow));
    }

    public Task ResetAsync(string key, CancellationToken cancellationToken = default)
    {
        ResetKeys.Add(key);
        _counters.Remove(key);
        return Task.CompletedTask;
    }

    public void Seed(string key, int count, TimeSpan? remaining = null)
    {
        _counters[key] = (count, clock.UtcNow.Add(remaining ?? TimeSpan.FromMinutes(15)));
    }

    public int Count(string key) => _counters.TryGetValue(key, out var entry) ? entry.Count : 0;
}

public sealed class FakeRequestContext : IRequestContext
{
    public string? IpAddress { get; set; } = "197.51.1.10";
    public string? UserAgent { get; set; } = "unit-test-agent";
    public string AcceptLanguage { get; set; } = "en-US,en;q=0.9";
    public string? Origin { get; set; } = "http://localhost:5173";
    public string Locale { get; set; } = "en";
}

public sealed class InMemoryUnitOfWork : IUnitOfWork
{
    public List<User> UsersList { get; } = [];
    public List<Otp> OtpsList { get; } = [];
    public List<UserSession> SessionsList { get; } = [];
    public List<SessionRefreshToken> RefreshTokensList { get; } = [];
    public List<AuthenticationEvent> AuthenticationEventsList { get; } = [];
    public int SaveCount { get; private set; }
    public int BeginCount { get; private set; }
    public int CommitCount { get; private set; }
    public int RollbackCount { get; private set; }

    public IUserRepository Users { get; }
    public IOtpRepository Otps { get; }
    public IUserSessionRepository UserSessions { get; }
    public ISessionRefreshTokenRepository SessionRefreshTokens { get; }
    public IAuthenticationEventRepository AuthenticationEvents { get; }

    public InMemoryUnitOfWork()
    {
        Users = new FakeUserRepository(UsersList);
        Otps = new FakeOtpRepository(OtpsList);
        UserSessions = new FakeUserSessionRepository(SessionsList);
        SessionRefreshTokens = new FakeSessionRefreshTokenRepository(RefreshTokensList);
        AuthenticationEvents = new FakeAuthenticationEventRepository(AuthenticationEventsList);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(1);
    }

    public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        BeginCount++;
        return Task.CompletedTask;
    }

    public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        CommitCount++;
        return Task.CompletedTask;
    }

    public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        RollbackCount++;
        return Task.CompletedTask;
    }

    private sealed class FakeUserRepository(List<User> users) : IUserRepository
    {
        public Task AddAsync(User entity, CancellationToken cancellationToken = default)
        {
            users.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(User entity)
        {
            if (!users.Contains(entity))
            {
                users.Add(entity);
            }
        }

        public void Remove(User entity) => users.Remove(entity);
        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(users.FirstOrDefault(u => u.Id == id));
    }

    private sealed class FakeOtpRepository(List<Otp> otps) : IOtpRepository
    {
        public Task AddAsync(Otp entity, CancellationToken cancellationToken = default)
        {
            otps.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(Otp entity) { }
        public void Remove(Otp entity) => otps.Remove(entity);
        public Task<Otp?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(otps.FirstOrDefault(o => o.Id == id));

        public Task<Otp?> GetCurrentPendingAsync(Guid userId, OtpType type, CancellationToken cancellationToken = default) =>
            Task.FromResult(otps
                .Where(o => o.UserId == userId && o.Type == type && o.Status == OtpStatus.Pending)
                .OrderByDescending(o => o.IssuedAt)
                .FirstOrDefault());

        public Task<Otp?> GetLatestAsync(Guid userId, OtpType type, CancellationToken cancellationToken = default) =>
            Task.FromResult(otps
                .Where(o => o.UserId == userId && o.Type == type)
                .OrderByDescending(o => o.IssuedAt)
                .FirstOrDefault());

        public Task<List<Otp>> GetPendingAsync(Guid userId, OtpType type, CancellationToken cancellationToken = default) =>
            Task.FromResult(otps.Where(o => o.UserId == userId && o.Type == type && o.Status == OtpStatus.Pending).ToList());

        public Task<List<Otp>> GetAllPendingAsync(Guid userId, CancellationToken cancellationToken = default) =>
            Task.FromResult(otps.Where(o => o.UserId == userId && o.Status == OtpStatus.Pending).ToList());
    }

    private sealed class FakeUserSessionRepository(List<UserSession> sessions) : IUserSessionRepository
    {
        public Task AddAsync(UserSession entity, CancellationToken cancellationToken = default)
        {
            sessions.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(UserSession entity) { }
        public void Remove(UserSession entity) => sessions.Remove(entity);
        public Task<UserSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(sessions.FirstOrDefault(s => s.Id == id));

        public Task<List<UserSession>> GetActiveByUserIdAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken = default) =>
            Task.FromResult(sessions.Where(s => s.UserId == userId && s.RevokedAt is null && s.ExpiresAt > now).ToList());
    }

    private sealed class FakeSessionRefreshTokenRepository(List<SessionRefreshToken> tokens) : ISessionRefreshTokenRepository
    {
        public Task AddAsync(SessionRefreshToken entity, CancellationToken cancellationToken = default)
        {
            tokens.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(SessionRefreshToken entity) { }
        public void Remove(SessionRefreshToken entity) => tokens.Remove(entity);
        public Task<SessionRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
            Task.FromResult(tokens.FirstOrDefault(t => t.TokenHash == tokenHash));

        public Task<List<SessionRefreshToken>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
            Task.FromResult(tokens.Where(t => t.SessionId == sessionId).ToList());
    }

    private sealed class FakeAuthenticationEventRepository(List<AuthenticationEvent> events) : IAuthenticationEventRepository
    {
        public Task AddAsync(AuthenticationEvent entity, CancellationToken cancellationToken = default)
        {
            events.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(AuthenticationEvent entity) { }
        public void Remove(AuthenticationEvent entity) => events.Remove(entity);
    }
}

public sealed class MockUserManagerContext
{
    public List<User> Users { get; } = [];
    public List<(Guid UserId, UserLoginInfo Login)> Logins { get; } = [];
    private readonly Dictionary<Guid, string> _passwords = new();
    public Mock<UserManager<User>> Manager { get; }
    public bool FailNextCreate { get; set; }
    public bool FailNextUpdate { get; set; }
    public bool FailNextAddPassword { get; set; }
    public bool FailNextRemovePassword { get; set; }
    public bool FailNextAddLogin { get; set; }
    public bool ThrowDuplicateEmailOnCreate { get; set; }

    public MockUserManagerContext()
    {
        var store = new Mock<IUserStore<User>>();
        Manager = new Mock<UserManager<User>>(
            store.Object,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<User>(),
            Array.Empty<IUserValidator<User>>(),
            Array.Empty<IPasswordValidator<User>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<User>>.Instance);
        Manager.SetupGet(m => m.SupportsUserLogin).Returns(true);
        Manager.SetupGet(m => m.SupportsUserPassword).Returns(true);

        Manager.Setup(m => m.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((string email) => Users.FirstOrDefault(u =>
                string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(u.NormalizedEmail, email.ToUpperInvariant(), StringComparison.Ordinal)));

        Manager.Setup(m => m.FindByIdAsync(It.IsAny<string>()))
            .ReturnsAsync((string id) => Guid.TryParse(id, out var parsed)
                ? Users.FirstOrDefault(u => u.Id == parsed)
                : null);

        Manager.Setup(m => m.FindByLoginAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync((string provider, string key) =>
            {
                var login = Logins.FirstOrDefault(l =>
                    string.Equals(l.Login.LoginProvider, provider, StringComparison.OrdinalIgnoreCase) &&
                    l.Login.ProviderKey == key);
                return login == default ? null : Users.FirstOrDefault(u => u.Id == login.UserId);
            });

        Manager.Setup(m => m.GetLoginsAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) => Logins.Where(l => l.UserId == user.Id).Select(l => l.Login).ToList());

        Manager.Setup(m => m.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) =>
            {
                if (ThrowDuplicateEmailOnCreate || Users.Any(u => string.Equals(u.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    return IdentityResult.Failed(new IdentityError { Code = "DuplicateEmail", Description = "duplicate" });
                }

                if (FailNextCreate)
                {
                    FailNextCreate = false;
                    return IdentityResult.Failed(new IdentityError { Code = "CreateFailed", Description = "create failed" });
                }

                Users.Add(user);
                return IdentityResult.Success;
            });

        Manager.Setup(m => m.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
            .ReturnsAsync((User user, string password) =>
            {
                if (ThrowDuplicateEmailOnCreate || Users.Any(u => string.Equals(u.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    return IdentityResult.Failed(new IdentityError { Code = "DuplicateEmail", Description = "duplicate" });
                }

                if (FailNextCreate)
                {
                    FailNextCreate = false;
                    return IdentityResult.Failed(new IdentityError { Code = "CreateFailed", Description = "create failed" });
                }

                if (string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 128)
                {
                    return IdentityResult.Failed(new IdentityError { Code = "PasswordTooShort", Description = "Password policy failed." });
                }

                Users.Add(user);
                _passwords[user.Id] = password;
                user.PasswordHash = "hashed:" + password;
                return IdentityResult.Success;
            });

        Manager.Setup(m => m.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(() =>
            {
                if (FailNextUpdate)
                {
                    FailNextUpdate = false;
                    return IdentityResult.Failed(new IdentityError { Code = "UpdateFailed", Description = "update failed" });
                }

                return IdentityResult.Success;
            });

        Manager.Setup(m => m.CheckPasswordAsync(It.IsAny<User>(), It.IsAny<string>()))
            .ReturnsAsync((User user, string password) =>
                (user.PasswordHash is not null && user.PasswordHash == "hashed:" + password) ||
                (_passwords.TryGetValue(user.Id, out var stored) && stored == password));

        Manager.Setup(m => m.HasPasswordAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) => !string.IsNullOrEmpty(user.PasswordHash));

        Manager.Setup(m => m.AddPasswordAsync(It.IsAny<User>(), It.IsAny<string>()))
            .ReturnsAsync((User user, string password) =>
            {
                if (FailNextAddPassword || string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 128)
                {
                    FailNextAddPassword = false;
                    return IdentityResult.Failed(new IdentityError { Code = "PasswordTooShort", Description = "Password policy failed." });
                }

                _passwords[user.Id] = password;
                user.PasswordHash = "hashed:" + password;
                return IdentityResult.Success;
            });

        Manager.Setup(m => m.RemovePasswordAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) =>
            {
                if (FailNextRemovePassword)
                {
                    FailNextRemovePassword = false;
                    return IdentityResult.Failed(new IdentityError { Code = "RemovePasswordFailed", Description = "remove failed" });
                }

                _passwords.Remove(user.Id);
                user.PasswordHash = null;
                return IdentityResult.Success;
            });

        Manager.Setup(m => m.AddLoginAsync(It.IsAny<User>(), It.IsAny<UserLoginInfo>()))
            .ReturnsAsync((User user, UserLoginInfo info) =>
            {
                if (FailNextAddLogin)
                {
                    FailNextAddLogin = false;
                    return IdentityResult.Failed(new IdentityError { Code = "AddLoginFailed", Description = "add login failed" });
                }

                var conflict = Logins.Any(l => l.UserId == user.Id &&
                    (string.Equals(l.Login.LoginProvider, info.LoginProvider, StringComparison.OrdinalIgnoreCase) &&
                     l.Login.ProviderKey != info.ProviderKey ||
                     !string.Equals(l.Login.LoginProvider, info.LoginProvider, StringComparison.OrdinalIgnoreCase)));
                if (conflict)
                {
                    return IdentityResult.Failed(new IdentityError { Code = "LoginAlreadyAssociated", Description = "login already associated" });
                }

                Logins.Add((user.Id, info));
                return IdentityResult.Success;
            });
    }

    public void SeedUser(User user, string? password = null)
    {
        Users.Add(user);
        if (!string.IsNullOrEmpty(password))
        {
            _passwords[user.Id] = password;
            user.PasswordHash = "hashed:" + password;
        }
    }

    public void SeedLogin(Guid userId, string provider, string key)
    {
        Logins.Add((userId, new UserLoginInfo(provider, key, provider)));
    }
}

public static class AuthenticationTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 23, 10, 0, 0, TimeSpan.Zero);

    public static AuthSecurityOptions DefaultOptions() => new()
    {
        CodeExpiryMinutes = 10,
        MaxCodeAttempts = 5,
        IssuanceLimit = 3,
        IssuanceWindowMinutes = 15,
        SignInFailureLimit = 5,
        SignInFailureWindowMinutes = 15,
        PasswordMinLength = 8,
        PasswordMaxLength = 128,
        AccessTokenMinutes = 15,
        RefreshWindowDays = 30,
        FrontendBaseUrl = "http://localhost:5173",
        AllowedOrigins = ["http://localhost:5173"],
        CodePepper = "unit-test-pepper"
    };

    public static JwtOptions DefaultJwtOptions() => new()
    {
        Issuer = "HardwareEcommerce.Api",
        Audience = "HardwareEcommerce.Frontend",
        SigningKey = "unit-test-signing-key-at-least-thirty-two-chars",
        AccessTokenMinutes = 15
    };

    public static User PendingCustomer(string email = "customer@example.com", string fullName = "Mona Hassan", Guid? id = null)
    {
        var user = User.CreateCustomer(fullName, email.Trim().ToLowerInvariant(), Now, id);
        return user;
    }

    public static User ActiveCustomer(string email = "customer@example.com", string fullName = "Mona Hassan", string? password = "Password1!", string? phone = null, Guid? id = null)
    {
        var user = PendingCustomer(email, fullName, id);
        user.Activate(Now);
        if (password is not null)
        {
            user.PasswordHash = "hashed:" + password;
        }

        if (phone is not null)
        {
            user.SetPhoneNumber(phone, Now);
        }

        return user;
    }

    public static OptionsWrapper<AuthSecurityOptions> Options(AuthSecurityOptions? options = null) =>
        new(options ?? DefaultOptions());
}
