using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Domain.Rules;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Application.Features.Authentication.Common;

public sealed class OtpCacheEntry
{
    public Guid OtpId { get; set; }
    public Guid UserId { get; set; }
    public OtpType Type { get; set; }
    public string CodeHash { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public int FailedAttempts { get; set; }
    public OtpStatus Status { get; set; }
}

public sealed class OtpService(
    IUnitOfWork unitOfWork,
    ICodeHasher codeHasher,
    ICacheService cacheService,
    IClock clock,
    IOptions<AuthSecurityOptions> options,
    ILogger<OtpService>? logger = null)
{
    private readonly AuthSecurityOptions _options = options.Value;

    public static string CacheKey(OtpType type, string normalizedEmail) =>
        $"cache:otp:{type}:{Hashing.EmailHash(normalizedEmail)}";

    public async Task<(Otp Otp, string Code)> IssueAsync(
        User user,
        OtpType type,
        CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var existing = await unitOfWork.Otps.GetPendingAsync(user.Id, type, cancellationToken);
        foreach (var old in existing)
        {
            old.Supersede(now);
            unitOfWork.Otps.Update(old);
            await SafeRemoveAsync(CacheKey(type, Normalize(user.Email)), cancellationToken);
        }

        var code = OtpRules.GenerateCode();
        var codeHash = codeHasher.Hash(type, user.Id, code);
        var expiry = OtpRules.CalculateExpiry(now, TimeSpan.FromMinutes(_options.CodeExpiryMinutes));
        var otp = Otp.Issue(user.Id, type, codeHash, now, expiry);
        await unitOfWork.Otps.AddAsync(otp, cancellationToken);
        return (otp, code);
    }

    public async Task CacheIssuedAsync(Otp otp, string? normalizedEmail, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return;
        }

        var key = CacheKey(otp.Type, normalizedEmail);
        if (otp.Status == OtpStatus.Pending && otp.ExpiresAt > clock.UtcNow)
        {
            await SafeSetAsync(key, ToEntry(otp), otp.ExpiresAt - clock.UtcNow, cancellationToken);
        }
        else
        {
            await SafeRemoveAsync(key, cancellationToken);
        }
    }

    public Task RemoveCacheAsync(OtpType type, string? normalizedEmail, CancellationToken cancellationToken = default) =>
        string.IsNullOrWhiteSpace(normalizedEmail)
            ? Task.CompletedTask
            : SafeRemoveAsync(CacheKey(type, normalizedEmail), cancellationToken);

    public async Task<ErrorOr.ErrorOr<Otp>> VerifyAsync(
        User user,
        OtpType type,
        string code,
        CancellationToken cancellationToken = default)
    {
        var email = Normalize(user.Email);
        var key = CacheKey(type, email);
        var cached = await SafeGetAsync<OtpCacheEntry>(key, cancellationToken);

        Otp? otp = null;
        if (cached is not null)
        {
            otp = await unitOfWork.Otps.GetByIdAsync(cached.OtpId, cancellationToken);
        }

        otp ??= await unitOfWork.Otps.GetLatestAsync(user.Id, type, cancellationToken);
        if (otp is null || otp.UserId != user.Id || otp.Type != type)
        {
            return AuthErrors.CodeInvalid();
        }

        var now = clock.UtcNow;
        if (otp.Status == OtpStatus.Pending && otp.ExpiresAt <= now)
        {
            otp.Expire(now);
            unitOfWork.Otps.Update(otp);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await SafeRemoveAsync(key, cancellationToken);
            return AuthErrors.CodeExpired();
        }

        if (otp.Status == OtpStatus.Locked)
        {
            await SafeRemoveAsync(key, cancellationToken);
            return AuthErrors.CodeLocked();
        }

        if (otp.Status == OtpStatus.Expired)
        {
            await SafeRemoveAsync(key, cancellationToken);
            return AuthErrors.CodeExpired();
        }

        if (!otp.IsUsable(now))
        {
            await SafeRemoveAsync(key, cancellationToken);
            return AuthErrors.CodeInvalid();
        }

        if (!codeHasher.Verify(type, user.Id, code, otp.CodeHash))
        {
            var locked = otp.RegisterFailedAttempt(now, _options.MaxCodeAttempts);
            unitOfWork.Otps.Update(otp);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            if (locked)
            {
                await SafeRemoveAsync(key, cancellationToken);
                return AuthErrors.CodeLocked();
            }

            if (otp.ExpiresAt > clock.UtcNow)
            {
                await SafeSetAsync(key, ToEntry(otp), otp.ExpiresAt - clock.UtcNow, cancellationToken);
            }
            return AuthErrors.CodeInvalid();
        }

        otp.MarkUsed(now);
        unitOfWork.Otps.Update(otp);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await SafeRemoveAsync(key, cancellationToken);
        return otp;
    }

    public async Task VoidAsync(Otp otp, string? normalizedEmail, CancellationToken cancellationToken = default)
    {
        otp.Void(clock.UtcNow);
        unitOfWork.Otps.Update(otp);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await RemoveCacheAsync(otp.Type, normalizedEmail, cancellationToken);
    }

    public async Task SupersedeAllForUserAsync(User user, OtpType? exceptType = null, CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var pending = await unitOfWork.Otps.GetAllPendingAsync(user.Id, cancellationToken);
        foreach (var otp in pending.Where(o => exceptType is null || o.Type != exceptType))
        {
            otp.Supersede(now);
            unitOfWork.Otps.Update(otp);
            await SafeRemoveAsync(CacheKey(otp.Type, Normalize(user.Email)), cancellationToken);
        }
    }

    public async Task VoidPendingForTypeAsync(User user, OtpType type, CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var pending = await unitOfWork.Otps.GetPendingAsync(user.Id, type, cancellationToken);
        foreach (var otp in pending)
        {
            otp.Void(now);
            unitOfWork.Otps.Update(otp);
            await SafeRemoveAsync(CacheKey(type, Normalize(user.Email)), cancellationToken);
        }
    }

    private static string Normalize(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

    private async Task<T?> SafeGetAsync<T>(string key, CancellationToken cancellationToken)
    {
        try
        {
            return await cacheService.GetAsync<T>(key, cancellationToken);
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "OTP cache read failed; falling back to database");
            return default;
        }
    }

    private async Task SafeSetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken)
    {
        try
        {
            await cacheService.SetAsync(key, value, ttl, cancellationToken);
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "OTP cache write failed; continuing without cache");
        }
    }

    private async Task SafeRemoveAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            await cacheService.RemoveAsync(key, cancellationToken);
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "OTP cache invalidation failed; continuing without cache");
        }
    }

    private static OtpCacheEntry ToEntry(Otp otp) => new()
    {
        OtpId = otp.Id,
        UserId = otp.UserId,
        Type = otp.Type,
        CodeHash = otp.CodeHash,
        ExpiresAt = otp.ExpiresAt,
        FailedAttempts = otp.FailedAttempts,
        Status = otp.Status
    };
}
