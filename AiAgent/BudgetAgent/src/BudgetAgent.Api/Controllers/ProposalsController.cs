using BudgetAgent.Api.DTOs;
using BudgetAgent.Api.Filters;
using BudgetAgent.Application.DTOs.Proposals;
using BudgetAgent.Application.Proposals;
using BudgetAgent.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace BudgetAgent.Api.Controllers;

[ApiController]
[RequireUser]
[Route("api/proposals")]
public class ProposalsController(IProposalService proposals) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProposalView>>> List(
        [FromQuery] ProposalStatus? status,
        [FromQuery] int? brandId,
        [FromHeader(Name = RequestHeaders.UserId)] string userId,
        CancellationToken cancellationToken)
    {
        return Ok(await proposals.ListAsync(userId, status, brandId, cancellationToken));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProposalDetailsResponse>> Get(
        string id,
        [FromHeader(Name = RequestHeaders.UserId)] string userId,
        CancellationToken cancellationToken)
    {
        return Ok(await proposals.GetAsync(id, userId, cancellationToken));
    }

    [HttpPost("{id}/accept")]
    public async Task<ActionResult<ProposalView>> Accept(
        string id,
        [FromHeader(Name = RequestHeaders.UserId)] string userId,
        CancellationToken cancellationToken)
    {
        return Ok(await proposals.AcceptAsync(id, userId, cancellationToken));
    }

    [HttpPost("{id}/reject")]
    public async Task<ActionResult<ProposalView>> Reject(
        string id,
        RejectRequest request,
        [FromHeader(Name = RequestHeaders.UserId)] string userId,
        CancellationToken cancellationToken)
    {
        return Ok(await proposals.RejectAsync(id, userId, request.Reason, cancellationToken));
    }
}
