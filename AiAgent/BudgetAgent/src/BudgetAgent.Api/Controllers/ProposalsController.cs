using BudgetAgent.Api.DTOs;
using BudgetAgent.Api.Filters;
using BudgetAgent.Application.DTOs.Proposals;
using BudgetAgent.Application.Proposals;
using Microsoft.AspNetCore.Mvc;

namespace BudgetAgent.Api.Controllers;

[ApiController]
[RequireUser]
[Route("api/[controller]")]
public class ProposalsController(IProposalService proposalService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProposalView>>> GetAllAsync(
        [FromQuery] ProposalsQueryRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await proposalService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProposalDetailsResponse>> GetAsync(string id, CancellationToken cancellationToken)
    {
        return Ok(await proposalService.GetAsync(id, cancellationToken));
    }

    [HttpPost("{id}/accept")]
    public async Task<ActionResult<ProposalView>> AcceptAsync(string id, CancellationToken cancellationToken)
    {
        return Ok(await proposalService.AcceptAsync(id, cancellationToken));
    }

    [HttpPost("{id}/reject")]
    public async Task<ActionResult<ProposalView>> RejectAsync(string id, RejectRequest request, CancellationToken cancellationToken)
    {
        return Ok(await proposalService.RejectAsync(id, request.Reason, cancellationToken));
    }
}
