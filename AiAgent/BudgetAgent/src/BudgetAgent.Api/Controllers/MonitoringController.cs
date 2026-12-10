using BudgetAgent.Api.DTOs;
using BudgetAgent.Application.DTOs.Audit;
using BudgetAgent.Application.DTOs.Notifications;
using BudgetAgent.Application.Monitoring;
using BudgetAgent.Application.Policy;
using BudgetAgent.Domain.Options;
using CompanyManagement.Common.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetAgent.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class MonitoringController(IMonitoringService monitoringService, IPolicyState policyState) : ControllerBase
{
    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotificationsAsync(
        [FromQuery] int? brandId,
        CancellationToken cancellationToken)
    {
        return Ok(await monitoringService.GetNotificationsAsync(brandId, cancellationToken));
    }

    [HttpGet("audit/{runId}")]
    public IActionResult GetRun(string runId)
    {
        return Ok(monitoringService.GetRun(runId));
    }

    [HttpGet("audit")]
    public IActionResult GetRecent([FromQuery] int limit = 100)
    {
        return Ok(monitoringService.GetRecent(Math.Clamp(limit, 1, 1000)));
    }

    [Authorize(Roles = AuthRoles.SystemAgent)]
    [HttpGet("admin/policy")]
    public IActionResult GetPolicy()
    {
        return Ok(policyState.Current);
    }

    [Authorize(Roles = AuthRoles.SystemAgent)]
    [HttpPut("admin/kill-switch")]
    public IActionResult SetKillSwitch(KillSwitchRequest request)
    {
        policyState.SetKillSwitch(request.Enabled);
        return Ok(policyState.Current);
    }
}
