namespace HardwareEcommerce.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
