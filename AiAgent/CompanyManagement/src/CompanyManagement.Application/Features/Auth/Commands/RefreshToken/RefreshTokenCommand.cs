using CompanyManagement.Common.Messaging;
using CompanyManagement.Application.Models.Auth;

namespace CompanyManagement.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand : ICommand<LoginResponse>;
