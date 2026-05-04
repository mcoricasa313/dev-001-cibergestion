using MediatR;
using NPS.Application.Abstractions.Data;
using NPS.Domain.Entities;
using NPS.Domain.Enums;

namespace NPS.Application.Features.Votes.SubmitVote;

public sealed record SubmitVoteCommand(Guid UserId, byte Score) : IRequest<Unit>;

public sealed class SubmitVoteCommandHandler : IRequestHandler<SubmitVoteCommand, Unit>
{
    private readonly IUserRepository _users;
    private readonly IVoteRepository _votes;

    public SubmitVoteCommandHandler(IUserRepository users, IVoteRepository votes)
    {
        _users = users;
        _votes = votes;
    }

    public async Task<Unit> Handle(SubmitVoteCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            throw new UnauthorizedAccessException();

        if (user.Role != UserRole.Votante)
            throw new InvalidOperationException("Solo los usuarios votantes pueden registrar una calificación.");

        if (await _votes.ExistsForUserAsync(request.UserId, cancellationToken))
            throw new InvalidOperationException("Ya registró su calificación. Solo se permite una vez.");

        await _votes.InsertAsync(new Vote
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Score = request.Score,
            CreatedAtUtc = DateTime.UtcNow
        }, cancellationToken);

        return Unit.Value;
    }
}
