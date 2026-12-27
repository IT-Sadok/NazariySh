using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Interfaces;

public interface IAuthTokenService
{
    Task<LoginResponse> IssueAsync(User user, RefreshToken? replacedToken, CancellationToken cancellationToken);
}
