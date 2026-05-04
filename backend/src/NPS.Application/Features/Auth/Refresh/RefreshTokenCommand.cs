using MediatR;
using NPS.Application.Abstractions.Data;
using NPS.Application.Abstractions.Security;
using NPS.Application.Contracts.Auth;
using NPS.Domain.Entities;
using NPS.Domain.Enums;

namespace NPS.Application.Features.Auth.Refresh;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<AuthTokensDto>;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthTokensDto>
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IJwtTokenService _jwt;

    public RefreshTokenCommandHandler(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IJwtTokenService jwt)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _jwt = jwt;
    }

    public async Task<AuthTokensDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var stored = await _refreshTokens.GetActiveByTokenAsync(request.RefreshToken.Trim(), cancellationToken);

        if (stored is null || stored.ExpiresAtUtc <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token inválido o expirado.");

        var user = await _users.GetByIdAsync(stored.UserId, cancellationToken);
        if (user is null || user.IsLocked)
            throw new UnauthorizedAccessException("Refresh token inválido o expirado.");

        await _refreshTokens.RevokeAsync(stored.Id, DateTime.UtcNow, cancellationToken);

        var access = _jwt.GenerateAccessToken(user.Id, user.Username, user.Role);
        var newRefresh = _jwt.GenerateRefreshToken();
        var refreshExpires = DateTime.UtcNow.AddDays(7);

        await _refreshTokens.InsertAsync(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefresh,
            ExpiresAtUtc = refreshExpires,
            CreatedAtUtc = DateTime.UtcNow,
            RevokedAtUtc = null
        }, cancellationToken);

        return new AuthTokensDto(
            access.Token,
            newRefresh,
            access.ExpiresAtUtc,
            refreshExpires,
            user.Username,
            user.Role == UserRole.Administrador ? "Administrador" : "Votante");
    }
}
