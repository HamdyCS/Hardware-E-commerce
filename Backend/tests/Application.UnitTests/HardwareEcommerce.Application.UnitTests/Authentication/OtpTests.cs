using System.Reflection;
using System.Text.RegularExpressions;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Domain.Rules;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class OtpTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 23, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(OtpType.VerifyEmail, 1)]
    [InlineData(OtpType.EmailSignIn, 2)]
    [InlineData(OtpType.ResetPassword, 3)]
    public void OtpType_Should_HaveStableContractValue(OtpType type, int expected)
    {
        Assert.Equal(expected, (int)type);
    }

    [Fact]
    public void GenerateCode_Should_ReturnSixNumericDigits()
    {
        for (var i = 0; i < 200; i++)
        {
            var code = OtpRules.GenerateCode();
            Assert.Matches(@"^[0-9]{6}$", code);
        }
    }

    [Fact]
    public void Issue_Should_StoreHashOnly_AndNeverPlaintextCode()
    {
        var otp = Otp.Issue(Guid.NewGuid(), OtpType.VerifyEmail, "hash-value", Now, Now.AddMinutes(10));

        Assert.Equal(OtpStatus.Pending, otp.Status);
        Assert.Equal("hash-value", otp.CodeHash);
        Assert.Equal(0, otp.FailedAttempts);
        var properties = typeof(Otp).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name).ToList();
        Assert.DoesNotContain(properties, p => p.Equals("Code", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(properties, p => p == "CodeHash");
    }

    [Fact]
    public void ExpiryBoundary_Should_BeExactlyTenMinutes()
    {
        var expiry = OtpRules.CalculateExpiry(Now, TimeSpan.FromMinutes(10));
        Assert.Equal(Now.AddMinutes(10), expiry);

        var otp = Otp.Issue(Guid.NewGuid(), OtpType.VerifyEmail, "hash", Now, expiry);
        Assert.True(otp.IsUsable(expiry.AddSeconds(-1)));
        Assert.False(otp.IsUsable(expiry));
        Assert.False(otp.IsUsable(expiry.AddSeconds(1)));
    }

    [Fact]
    public void RegisterFailedAttempt_Should_LockAtFiveAttempts()
    {
        var otp = Otp.Issue(Guid.NewGuid(), OtpType.VerifyEmail, "hash", Now, Now.AddMinutes(10));

        for (var attempt = 1; attempt <= 4; attempt++)
        {
            Assert.False(otp.RegisterFailedAttempt(Now, 5));
            Assert.Equal(attempt, otp.FailedAttempts);
            Assert.Equal(OtpStatus.Pending, otp.Status);
        }

        Assert.True(otp.RegisterFailedAttempt(Now, 5));
        Assert.Equal(5, otp.FailedAttempts);
        Assert.Equal(OtpStatus.Locked, otp.Status);
        Assert.Equal(Now, otp.LockedAt);
        Assert.False(otp.IsUsable(Now));
    }

    [Fact]
    public void OnlyPendingCodes_Should_BeConsumableOrTransitionsApplied()
    {
        var used = Otp.Issue(Guid.NewGuid(), OtpType.VerifyEmail, "hash", Now, Now.AddMinutes(10));
        used.MarkUsed(Now);
        Assert.Equal(OtpStatus.Used, used.Status);
        used.Supersede(Now);
        used.Void(Now);
        used.Expire(Now);
        Assert.Equal(OtpStatus.Used, used.Status);
        Assert.False(used.IsUsable(Now));

        var superseded = Otp.Issue(Guid.NewGuid(), OtpType.VerifyEmail, "hash", Now, Now.AddMinutes(10));
        superseded.Supersede(Now);
        Assert.Equal(OtpStatus.Superseded, superseded.Status);
        Assert.Equal(Now, superseded.SupersededAt);
        superseded.MarkUsed(Now);
        Assert.Equal(OtpStatus.Superseded, superseded.Status);
        Assert.False(superseded.IsUsable(Now));

        var voided = Otp.Issue(Guid.NewGuid(), OtpType.VerifyEmail, "hash", Now, Now.AddMinutes(10));
        voided.Void(Now);
        Assert.Equal(OtpStatus.Superseded, voided.Status);
        Assert.False(voided.IsUsable(Now));

        var expired = Otp.Issue(Guid.NewGuid(), OtpType.VerifyEmail, "hash", Now, Now.AddMinutes(10));
        expired.Expire(Now.AddMinutes(10));
        Assert.Equal(OtpStatus.Expired, expired.Status);
        Assert.False(expired.IsUsable(Now.AddMinutes(10)));
    }

    [Fact]
    public void Supersede_Should_BeTerminal_AndNotOverrideAlreadyLockedCode()
    {
        var locked = Otp.Issue(Guid.NewGuid(), OtpType.ResetPassword, "hash", Now, Now.AddMinutes(10));
        for (var i = 0; i < 5; i++)
        {
            locked.RegisterFailedAttempt(Now, 5);
        }

        locked.Supersede(Now);
        Assert.Equal(OtpStatus.Locked, locked.Status);
        Assert.Null(locked.SupersededAt);
    }
}
