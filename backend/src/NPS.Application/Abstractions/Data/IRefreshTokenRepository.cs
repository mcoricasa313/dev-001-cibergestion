using NPS.Domain.Entities;

namespace NPS.Application.Abstractions.Data;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetActiveByTokenAsync(string token, CancellationToken cancellationToken);
    Task InsertAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
    Task RevokeAsync(Guid id, DateTime revokedAtUtc, CancellationToken cancellationToken);
}
