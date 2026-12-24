using HardwareEcommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HardwareEcommerce.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Otp> Otps => Set<Otp>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<SessionRefreshToken> SessionRefreshTokens => Set<SessionRefreshToken>();
    public DbSet<AuthenticationEvent> AuthenticationEvents => Set<AuthenticationEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        builder.Entity<IdentityUserLogin<Guid>>()
            .HasIndex(l => new { l.UserId, l.LoginProvider })
            .IsUnique()
            .HasDatabaseName("IX_AspNetUserLogins_UserId_LoginProvider");
    }
}
