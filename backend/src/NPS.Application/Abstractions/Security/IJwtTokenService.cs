using NPS.Domain.Enums;

namespace NPS.Application.Abstractions.Security;

public sealed record GeneratedAccessToken(string Token, DateTime ExpiresAtUtc);

public interface IJwtTokenService
{
    GeneratedAccessToken GenerateAccessToken(Guid userId, string username, UserRole role);
    string GenerateRefreshToken();
}
