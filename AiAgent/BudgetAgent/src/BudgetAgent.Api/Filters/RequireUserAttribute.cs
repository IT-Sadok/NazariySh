using BudgetAgent.Api.Models;
using BudgetAgent.Api.ExceptionHandling;
using CompanyManagement.Common.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BudgetAgent.Api.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireUserAttribute : Attribute, IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        if (string.IsNullOrWhiteSpace(context.HttpContext.Request.Headers[RequestHeaders.UserId]))
        {
            throw new UnauthorizedException("The X-User-Id header is required.");
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}
