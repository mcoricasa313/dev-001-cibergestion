using FluentValidation;

namespace NPS.Application.Features.Votes.SubmitVote;

public sealed class SubmitVoteCommandValidator : AbstractValidator<SubmitVoteCommand>
{
    public SubmitVoteCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Score).InclusiveBetween((byte)0, (byte)10);
    }
}
