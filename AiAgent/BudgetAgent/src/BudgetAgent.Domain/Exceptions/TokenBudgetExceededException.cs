using System.Net;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Domain.Exceptions;

public class TokenBudgetExceededException : DomainException
{
    public TokenBudgetExceededException(long maxTokens, long totalTokens)
        : base(
            $"The token budget of {maxTokens} tokens for this run is used up ({totalTokens} used).",
            HttpStatusCode.UnprocessableEntity)
    {
    }
}
