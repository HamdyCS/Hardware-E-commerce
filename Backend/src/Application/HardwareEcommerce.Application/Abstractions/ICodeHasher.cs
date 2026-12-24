namespace HardwareEcommerce.Application.Abstractions;

public interface ICodeHasher
{
    string Hash(Domain.Enums.OtpType type, Guid userId, string code);
    bool Verify(Domain.Enums.OtpType type, Guid userId, string code, string hash);
}
