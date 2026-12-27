using Microsoft.AspNetCore.Identity;

namespace CompanyManagement.Application.Extensions;

public static class IdentityResultExtensions
{
    public static void EnsureSucceeded(this IdentityResult result, string message)
    {
        if (result.Succeeded)
        {
            return;
        }

        var details = string.Join(", ", result.Errors.Select(e => e.Description));
        throw new InvalidOperationException($"{message}: {details}");
    }
}
