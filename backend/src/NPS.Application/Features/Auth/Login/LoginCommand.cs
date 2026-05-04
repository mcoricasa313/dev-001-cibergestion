using MediatR;
using NPS.Application.Abstractions.Data;
using NPS.Application.Abstractions.Security;
using NPS.Application.Contracts.Auth;
using NPS.Domain.Entities;
using NPS.Domain.Enums;

namespace NPS.Application.Features.Auth.Login;

public sealed record LoginCommand(string Username, string Password) : IRequest<AuthTokensDto>;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthTokensDto>
{
    private const int MaxAttempts = 3;

    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwt;

    public LoginCommandHandler(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwt)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _passwordHasher = passwordHasher;
        _jwt = jwt;
    }

    public async Task<AuthTokensDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByUsernameAsync(request.Username.Trim(), cancellationToken);

        if (user is null)
            throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");

        if (user.IsLocked)
            throw new InvalidOperationException("La cuenta está bloqueada por intentos fallidos de acceso.");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= MaxAttempts)
                user.IsLocked = true;

            await _users.UpdateAsync(user, cancellationToken);
            throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");
        }

        user.FailedLoginAttempts = 0;
        await _users.UpdateAsync(user, cancellationToken);

        var access = _jwt.GenerateAccessToken(user.Id, user.Username, user.Role);
        var refreshTokenValue = _jwt.GenerateRefreshToken();
        var refreshExpires = DateTime.UtcNow.AddDays(7);

        await _refreshTokens.InsertAsync(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAtUtc = refreshExpires,
            CreatedAtUtc = DateTime.UtcNow,
            RevokedAtUtc = null
        }, cancellationToken);

        return new AuthTokensDto(
            access.Token,
            refreshTokenValue,
            access.ExpiresAtUtc,
            refreshExpires,
            user.Username,
            RoleClaimFormatter.ToClaim(user.Role));
    }
}

internal static class RoleClaimFormatter
{
    public static string ToClaim(UserRole role) =>
        role == UserRole.Administrador ? "Administrador" : "Votante";
}
