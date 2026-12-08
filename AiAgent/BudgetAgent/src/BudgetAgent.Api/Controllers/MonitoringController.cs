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
public class MonitoringController(IMonitoringService monitoring, IPolicyState policyState) : ControllerBase
{
    [RequireUser]
    [HttpGet("notifications")]
    public async Task<ActionResult<IReadOnlyList<Notification>>> GetNotifications(
        [FromQuery] int? brandId,
        [FromHeader(Name = RequestHeaders.UserId)] string userId,
        CancellationToken cancellationToken)
    {
        return Ok(await monitoring.GetNotificationsAsync(userId, brandId, cancellationToken));
    }

    [RequireUser]
    [HttpGet("audit/{runId}")]
    public ActionResult<IReadOnlyList<AuditEvent>> GetRun(string runId, [FromHeader(Name = RequestHeaders.UserId)] string userId)
    {
        return Ok(monitoring.GetRun(userId, runId));
    }

    [RequireUser]
    [HttpGet("audit")]
    public ActionResult<IReadOnlyList<AuditEvent>> GetRecent([FromHeader(Name = RequestHeaders.UserId)] string userId, [FromQuery] int limit = 100)
    {
        return Ok(monitoring.GetRecent(userId, Math.Clamp(limit, 1, 1000)));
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
