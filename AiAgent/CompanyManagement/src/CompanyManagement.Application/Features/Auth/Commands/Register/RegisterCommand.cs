using CompanyManagement.Common.Mediator;
using CompanyManagement.Application.Models.Auth;

namespace CompanyManagement.Application.Features.Auth.Commands.Register;

public record RegisterCommand(RegisterRequest Request) : ICommand<AuthUserResponse>;
