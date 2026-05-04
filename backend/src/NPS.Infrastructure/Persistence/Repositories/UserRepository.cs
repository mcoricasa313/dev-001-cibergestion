using Dapper;
using NPS.Application.Abstractions.Data;
using NPS.Domain.Entities;
using NPS.Domain.Enums;

namespace NPS.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly ISqlConnectionFactory _factory;

    public UserRepository(ISqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            SELECT Id, Username, PasswordHash, Role, FailedLoginAttempts, IsLocked, CreatedAtUtc
            FROM Users
            WHERE Username = @Username
            """;

        var row = await connection.QuerySingleOrDefaultAsync<UserRow>(
            new CommandDefinition(sql, new { Username = username }, cancellationToken: cancellationToken));

        return row is null ? null : Map(row);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            SELECT Id, Username, PasswordHash, Role, FailedLoginAttempts, IsLocked, CreatedAtUtc
            FROM Users
            WHERE Id = @Id
            """;

        var row = await connection.QuerySingleOrDefaultAsync<UserRow>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));

        return row is null ? null : Map(row);
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            UPDATE Users SET
                PasswordHash = @PasswordHash,
                Role = @Role,
                FailedLoginAttempts = @FailedLoginAttempts,
                IsLocked = @IsLocked
            WHERE Id = @Id
            """;

        await connection.ExecuteAsync(new CommandDefinition(sql, new
        {
            user.Id,
            user.PasswordHash,
            Role = (byte)user.Role,
            user.FailedLoginAttempts,
            IsLocked = user.IsLocked ? 1 : 0
        }, cancellationToken: cancellationToken));
    }

    private static User Map(UserRow row) => new()
    {
        Id = row.Id,
        Username = row.Username,
        PasswordHash = row.PasswordHash,
        Role = (UserRole)row.Role,
        FailedLoginAttempts = row.FailedLoginAttempts,
        IsLocked = row.IsLocked,
        CreatedAtUtc = row.CreatedAtUtc
    };

    private sealed class UserRow
    {
        public Guid Id { get; init; }
        public string Username { get; init; } = string.Empty;
        public string PasswordHash { get; init; } = string.Empty;
        public byte Role { get; init; }
        public int FailedLoginAttempts { get; init; }
        public bool IsLocked { get; init; }
        public DateTime CreatedAtUtc { get; init; }
    }
}
