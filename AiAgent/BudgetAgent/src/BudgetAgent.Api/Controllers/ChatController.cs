using BudgetAgent.Api.Filters;
using BudgetAgent.Api.Mapping;
using BudgetAgent.Api.Models;
using BudgetAgent.Application.Agent;
using BudgetAgent.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace BudgetAgent.Api.Controllers;

[ApiController]
[RequireUser]
[Route("api/[controller]")]
public class ChatController(IAgentRunner runner, IUserContext userContext) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> AskAsync(ChatRequest request, CancellationToken cancellationToken)
    {
        var result = await runner.RunAsync(request.ToRunRequest(userContext.UserId), cancellationToken);
        return Ok(result.ToResponse());
    }
}
