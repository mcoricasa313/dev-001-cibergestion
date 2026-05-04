using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPS.Application.Features.Votes.SubmitVote;

namespace NPS.Api.Controllers;

[ApiController]
[Authorize(Roles = "Votante")]
[Route("api/[controller]")]
public sealed class VotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public VotesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] SubmitVoteRequest body, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        await _mediator.Send(new SubmitVoteCommand(userId.Value, body.Score), cancellationToken);
        return NoContent();
    }

    private Guid? GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);

        return Guid.TryParse(sub, out var id) ? id : null;
    }

    public sealed record SubmitVoteRequest(byte Score);
}
