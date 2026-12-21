using CompanyManagement.Common.Mediator;
using CompanyManagement.Application.Models.Auth;

namespace CompanyManagement.Application.Features.Auth.Commands.Login;

public record LoginCommand(LoginRequest Request) : ICommand<LoginResponse>;
