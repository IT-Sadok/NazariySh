using BudgetAgent.Api.DTOs;
using BudgetAgent.Api.Filters;
using BudgetAgent.Application.DTOs.Audit;
using BudgetAgent.Application.DTOs.Notifications;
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
    public async Task<ActionResult<IReadOnlyList<Notification>>> GetNotificationsAsync(
        [FromQuery] int? brandId,
        CancellationToken cancellationToken)
    {
        return Ok(await monitoringService.GetNotificationsAsync(brandId, cancellationToken));
    }

    [RequireUser]
    [HttpGet("audit/{runId}")]
    public ActionResult<IReadOnlyList<AuditEvent>> GetRun(string runId)
    {
        return Ok(monitoringService.GetRun(runId));
    }

    [RequireUser]
    [HttpGet("audit")]
    public ActionResult<IReadOnlyList<AuditEvent>> GetRecent([FromQuery] int limit = 100)
    {
        return Ok(monitoringService.GetRecent(Math.Clamp(limit, 1, 1000)));
    }

    [HttpGet("admin/policy")]
    public ActionResult<PolicyOptions> GetPolicy()
    {
        return Ok(policyState.Current);
    }

    [HttpPut("admin/kill-switch")]
    public ActionResult<PolicyOptions> SetKillSwitch(KillSwitchRequest request)
    {
        policyState.SetKillSwitch(request.Enabled);
        return Ok(policyState.Current);
    }
}
