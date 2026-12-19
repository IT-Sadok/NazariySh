using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Application.Common;

internal static class RequestGuard
{
    public static int RequiredId(int? value)
    {
        return value ?? throw new ConflictException("Proposal is missing a required target id.");
    }
}
