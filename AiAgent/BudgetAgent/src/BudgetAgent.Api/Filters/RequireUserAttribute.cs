using BudgetAgent.Api.DTOs;
using BudgetAgent.Api.ExceptionHandling;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BudgetAgent.Api.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireUserAttribute : Attribute, IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        if (string.IsNullOrWhiteSpace(context.HttpContext.Request.Headers[RequestHeaders.UserId]))
        {
            throw new MissingUserException();
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}
