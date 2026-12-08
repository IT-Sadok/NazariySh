using BudgetAgent.Api.DTOs;
using BudgetAgent.Api.Filters;
using BudgetAgent.Application.Agent;
using BudgetAgent.Application.DTOs.Agent;
using BudgetAgent.Domain.Proposals;
using Microsoft.AspNetCore.Mvc;

namespace BudgetAgent.Api.Controllers;

[ApiController]
[RequireUser]
[Route("api/chat")]
public class ChatController(IAgentRunner runner) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Ask(
        ChatRequest request,
        [FromHeader(Name = RequestHeaders.UserId)] string userId,
        CancellationToken cancellationToken)
    {
        var result = await runner.RunAsync(new AgentRunRequest(userId, request.Message, RunTrigger.OnDemand), cancellationToken);

        return Ok(new ChatResponse(
            result.RunId,
            result.Outcome,
            result.Answer,
            result.Grounded,
            result.UngroundedFigures,
            result.Proposal,
            result.Usage,
            result.ToolCalls.Select(c => c.IsError ? $"{c.Name} (error)" : c.Name).ToList(),
            result.LatencyMs));
    }
}
