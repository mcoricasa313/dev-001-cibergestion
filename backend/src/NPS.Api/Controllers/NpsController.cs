using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPS.Application.Features.Nps.GetNps;

namespace NPS.Api.Controllers;

[ApiController]
[Authorize(Roles = "Administrador")]
[Route("api/[controller]")]
public sealed class NpsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NpsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetNpsQuery(), cancellationToken);
        return Ok(result);
    }
}
