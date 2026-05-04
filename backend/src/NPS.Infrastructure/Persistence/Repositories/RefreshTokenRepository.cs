using Dapper;
using NPS.Application.Abstractions.Data;
using NPS.Domain.Entities;

namespace NPS.Infrastructure.Persistence.Repositories;

public sealed class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ISqlConnectionFactory _factory;

    public RefreshTokenRepository(ISqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<RefreshToken?> GetActiveByTokenAsync(string token, CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            SELECT Id, UserId, Token, ExpiresAtUtc, CreatedAtUtc, RevokedAtUtc
            FROM RefreshTokens
            WHERE Token = @Token
              AND RevokedAtUtc IS NULL
              AND ExpiresAtUtc > SYSUTCDATETIME()
            """;

        return await connection.QuerySingleOrDefaultAsync<RefreshToken>(
            new CommandDefinition(sql, new { Token = token }, cancellationToken: cancellationToken));
    }

    public async Task InsertAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            INSERT INTO RefreshTokens (Id, UserId, Token, ExpiresAtUtc, CreatedAtUtc, RevokedAtUtc)
            VALUES (@Id, @UserId, @Token, @ExpiresAtUtc, @CreatedAtUtc, @RevokedAtUtc)
            """;

        await connection.ExecuteAsync(new CommandDefinition(sql, new
        {
            refreshToken.Id,
            refreshToken.UserId,
            refreshToken.Token,
            refreshToken.ExpiresAtUtc,
            refreshToken.CreatedAtUtc,
            refreshToken.RevokedAtUtc
        }, cancellationToken: cancellationToken));
    }

    public async Task RevokeAsync(Guid id, DateTime revokedAtUtc, CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            UPDATE RefreshTokens SET RevokedAtUtc = @RevokedAtUtc
            WHERE Id = @Id
            """;

        await connection.ExecuteAsync(new CommandDefinition(sql, new { Id = id, RevokedAtUtc = revokedAtUtc },
            cancellationToken: cancellationToken));
    }
}
