using BudgetAgent.Api.DTOs;
using BudgetAgent.Application.DTOs.Proposals;
using BudgetAgent.Application.Proposals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetAgent.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProposalsController(IProposalService proposalService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] ProposalsQueryRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await proposalService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAsync(string id, CancellationToken cancellationToken)
    {
        return Ok(await proposalService.GetAsync(id, cancellationToken));
    }

    [HttpPost("{id}/accept")]
    public async Task<IActionResult> AcceptAsync(string id, CancellationToken cancellationToken)
    {
        return Ok(await proposalService.AcceptAsync(id, cancellationToken));
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectAsync(string id, RejectRequest request, CancellationToken cancellationToken)
    {
        return Ok(await proposalService.RejectAsync(id, request.Reason, cancellationToken));
    }
}
