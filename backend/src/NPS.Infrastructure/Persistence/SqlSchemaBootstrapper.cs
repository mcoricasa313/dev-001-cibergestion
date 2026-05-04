using System.Text.RegularExpressions;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace NPS.Infrastructure.Persistence;

public static class SqlSchemaBootstrapper
{
    private static readonly Regex GoSplitter = new(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

    public static async Task ApplyIfConfiguredAsync(
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var masterCs = configuration.GetConnectionString("MasterConnection");
        var sqlPath = Path.Combine(AppContext.BaseDirectory, "database", "docker_bootstrap.sql");

        if (string.IsNullOrWhiteSpace(masterCs))
            return;

        if (!File.Exists(sqlPath))
        {
            logger.LogWarning("No se encontró {SqlPath}; se omite bootstrap de esquema.", sqlPath);
            return;
        }

        var script = await File.ReadAllTextAsync(sqlPath, cancellationToken);
        var batches = GoSplitter.Split(script)
            .Select(b => b.Trim())
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .ToList();

        await using var conn = new SqlConnection(masterCs);
        await conn.OpenAsync(cancellationToken);

        foreach (var batch in batches)
        {
            if (batch.StartsWith("USE ", StringComparison.OrdinalIgnoreCase))
                continue;

            if (!batch.Contains("CREATE DATABASE", StringComparison.OrdinalIgnoreCase))
                continue;

            await conn.ExecuteAsync(new CommandDefinition(batch, cancellationToken: cancellationToken));
        }

        conn.ChangeDatabase("NPS_Dev");

        foreach (var batch in batches)
        {
            if (batch.StartsWith("USE ", StringComparison.OrdinalIgnoreCase))
                continue;

            if (batch.Contains("CREATE DATABASE", StringComparison.OrdinalIgnoreCase))
                continue;

            await conn.ExecuteAsync(new CommandDefinition(batch, cancellationToken: cancellationToken));
        }

        logger.LogInformation("Esquema NPS_Dev verificado o creado.");
    }
}
