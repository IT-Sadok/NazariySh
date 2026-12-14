using BudgetAgent.Api.Models;
using BudgetAgent.Api.Filters;
using BudgetAgent.Application.Models.Audit;
using BudgetAgent.Application.Models.Notifications;
using BudgetAgent.Application.Monitoring;
using BudgetAgent.Application.Policy;
using BudgetAgent.Domain.Options;
using Microsoft.AspNetCore.Mvc;

namespace BudgetAgent.Api.Controllers;

[ApiController]
[Route("api")]
public class MonitoringController(IMonitoringService monitoringService, IPolicyState policyState) : ControllerBase
{
    [RequireUser]
    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotificationsAsync(
        [FromQuery] int? brandId,
        CancellationToken cancellationToken)
    {
        return Ok(await monitoringService.GetNotificationsAsync(brandId, cancellationToken));
    }

    [RequireUser]
    [HttpGet("audit/{runId}")]
    public IActionResult GetRun(string runId)
    {
        return Ok(monitoringService.GetRun(runId));
    }

    [RequireUser]
    [HttpGet("audit")]
    public IActionResult GetRecent([FromQuery] int limit = 100)
    {
        return Ok(monitoringService.GetRecent(Math.Clamp(limit, 1, 1000)));
    }

    [HttpGet("admin/policy")]
    public IActionResult GetPolicy()
    {
        return Ok(policyState.Current);
    }

    [HttpPut("admin/kill-switch")]
    public IActionResult SetKillSwitch(KillSwitchRequest request)
    {
        policyState.SetKillSwitch(request.Enabled);
        return Ok(policyState.Current);
    }
}
