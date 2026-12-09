using BudgetAgent.Api.DTOs;
using BudgetAgent.Api.Filters;
using BudgetAgent.Application.Agent;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.DTOs.Agent;
using BudgetAgent.Domain.Proposals;
using Microsoft.AspNetCore.Mvc;

namespace BudgetAgent.Api.Controllers;

[ApiController]
[RequireUser]
[Route("api/[controller]")]
public class ChatController(IAgentRunner runner, IUserContext userContext) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ChatResponse>> AskAsync(ChatRequest request, CancellationToken cancellationToken)
    {
        var result = await runner.RunAsync(new AgentRunRequest(userContext.UserId, request.Message, RunTrigger.OnDemand), cancellationToken);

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
