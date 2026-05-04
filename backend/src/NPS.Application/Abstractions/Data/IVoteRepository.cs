using NPS.Domain.Entities;

namespace NPS.Application.Abstractions.Data;

public interface IVoteRepository
{
    Task<bool> ExistsForUserAsync(Guid userId, CancellationToken cancellationToken);
    Task InsertAsync(Vote vote, CancellationToken cancellationToken);
    Task<NpsAggregate> GetNpsAggregateAsync(CancellationToken cancellationToken);
}

public sealed record NpsAggregate(int Total, int Promoters, int Passives, int Detractors, decimal NpsScore);
