using CompanyManagement.Common.Messaging;
using CompanyManagement.Application.Models.Auth;

namespace CompanyManagement.Application.Features.Auth.Queries.GetCurrentUser;

public record GetCurrentUserQuery : IQuery<AuthUserResponse>;
