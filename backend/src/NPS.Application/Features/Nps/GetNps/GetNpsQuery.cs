using MediatR;
using NPS.Application.Abstractions.Data;
using NPS.Application.Contracts.Nps;

namespace NPS.Application.Features.Nps.GetNps;

public sealed record GetNpsQuery : IRequest<NpsResultDto>;

public sealed class GetNpsQueryHandler : IRequestHandler<GetNpsQuery, NpsResultDto>
{
    private readonly IVoteRepository _votes;

    public GetNpsQueryHandler(IVoteRepository votes)
    {
        _votes = votes;
    }

    public async Task<NpsResultDto> Handle(GetNpsQuery request, CancellationToken cancellationToken)
    {
        var aggregate = await _votes.GetNpsAggregateAsync(cancellationToken);

        return new NpsResultDto
        {
            TotalEncuestados = aggregate.Total,
            Promotores = aggregate.Promoters,
            Neutros = aggregate.Passives,
            Detractores = aggregate.Detractors,
            Nps = aggregate.NpsScore
        };
    }
}
