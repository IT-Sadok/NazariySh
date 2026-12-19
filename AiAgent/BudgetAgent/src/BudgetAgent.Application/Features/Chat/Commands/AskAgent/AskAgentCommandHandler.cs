using BudgetAgent.Application.Models.Chat;
using CompanyManagement.Common.Messaging;

namespace BudgetAgent.Application.Features.Chat.Commands.AskAgent;

internal sealed class AskAgentCommandHandler() : ICommandHandler<AskAgentCommand, ChatResponse>
{
    public async Task<ChatResponse> HandleAsync(AskAgentCommand command, CancellationToken cancellationToken)
    {
        return new ChatResponse($"Hello! You asked: '{command.Request.Message}'. This is a simulated response from the agent.");
    }
}
