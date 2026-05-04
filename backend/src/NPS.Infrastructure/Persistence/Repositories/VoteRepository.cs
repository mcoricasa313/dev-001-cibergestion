using Dapper;
using NPS.Application.Abstractions.Data;
using NPS.Domain.Entities;

namespace NPS.Infrastructure.Persistence.Repositories;

public sealed class VoteRepository : IVoteRepository
{
    private readonly ISqlConnectionFactory _factory;

    public VoteRepository(ISqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<bool> ExistsForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = "SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM Votes WHERE UserId = @UserId) THEN 1 ELSE 0 END AS BIT)";

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { UserId = userId }, cancellationToken: cancellationToken));
    }

    public async Task InsertAsync(Vote vote, CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            INSERT INTO Votes (Id, UserId, Score, CreatedAtUtc)
            VALUES (@Id, @UserId, @Score, @CreatedAtUtc)
            """;

        await connection.ExecuteAsync(new CommandDefinition(sql, new
        {
            vote.Id,
            vote.UserId,
            vote.Score,
            vote.CreatedAtUtc
        }, cancellationToken: cancellationToken));
    }

    public async Task<NpsAggregate> GetNpsAggregateAsync(CancellationToken cancellationToken)
    {
        await using var connection = (Microsoft.Data.SqlClient.SqlConnection)await _factory.CreateOpenConnectionAsync(cancellationToken);

        const string sql = """
            SELECT
                COUNT(*) AS Total,
                CAST(ISNULL(SUM(CASE WHEN Score >= 9 THEN 1 ELSE 0 END), 0) AS INT) AS Promoters,
                CAST(ISNULL(SUM(CASE WHEN Score IN (7, 8) THEN 1 ELSE 0 END), 0) AS INT) AS Passives,
                CAST(ISNULL(SUM(CASE WHEN Score <= 6 THEN 1 ELSE 0 END), 0) AS INT) AS Detractors
            FROM Votes
            """;

        var row = await connection.QuerySingleAsync<NpsRow>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        var total = row.Total;
        if (total == 0)
            return new NpsAggregate(0, 0, 0, 0, 0m);

        var promoters = row.Promoters;
        var passives = row.Passives;
        var detractors = row.Detractors;

        var nps = (decimal)(promoters - detractors) / total * 100m;
        return new NpsAggregate(total, promoters, passives, detractors, Math.Round(nps, 2));
    }

    private sealed class NpsRow
    {
        public int Total { get; init; }
        public int Promoters { get; init; }
        public int Passives { get; init; }
        public int Detractors { get; init; }
    }
}
