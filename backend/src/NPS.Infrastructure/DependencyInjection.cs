using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NPS.Application.Abstractions.Data;
using NPS.Application.Abstractions.Security;
using NPS.Domain.Enums;
using NPS.Infrastructure.Persistence;
using NPS.Infrastructure.Persistence.Repositories;
using NPS.Infrastructure.Security;
using NPS.Infrastructure.Security.Jwt;

namespace NPS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddScoped<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IVoteRepository, VoteRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        return services;
    }

    public static async Task EnsureDatabaseSeedAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        using var scope = services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<ISqlConnectionFactory>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeed");

        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await factory.CreateOpenConnectionAsync(cancellationToken);

        await EnsureUserAsync(connection, "admin", hasher.Hash("Admin123!"), UserRole.Administrador, logger, cancellationToken);
        await EnsureUserAsync(connection, "votante", hasher.Hash("Votante123!"), UserRole.Votante, logger, cancellationToken);
    }

    private static async Task EnsureUserAsync(
        Microsoft.Data.SqlClient.SqlConnection connection,
        string username,
        string passwordHash,
        UserRole role,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        const string existsSql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM Users WHERE Username = @Username) THEN 1 ELSE 0 END AS BIT)";
        var exists = await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(existsSql, new { Username = username }, cancellationToken: cancellationToken));

        if (exists)
            return;

        var id = Guid.NewGuid();
        const string insertSql = """
            INSERT INTO Users (Id, Username, PasswordHash, Role, FailedLoginAttempts, IsLocked, CreatedAtUtc)
            VALUES (@Id, @Username, @PasswordHash, @Role, 0, 0, SYSUTCDATETIME())
            """;

        await connection.ExecuteAsync(new CommandDefinition(insertSql, new
        {
            Id = id,
            Username = username,
            PasswordHash = passwordHash,
            Role = (byte)role
        }, cancellationToken: cancellationToken));

        logger.LogInformation("Usuario semilla creado: {Username}", username);
    }
}
