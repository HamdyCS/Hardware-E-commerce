using HardwareEcommerce.Application.Abstractions;

namespace HardwareEcommerce.Infrastructure.Common;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
