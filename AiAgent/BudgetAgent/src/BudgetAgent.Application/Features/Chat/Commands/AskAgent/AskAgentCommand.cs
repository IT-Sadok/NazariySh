using BudgetAgent.Application.Models.Chat;
using CompanyManagement.Common.Mediator;

namespace BudgetAgent.Application.Features.Chat.Commands.AskAgent;

public record AskAgentCommand(ChatMessageRequest Request) : ICommand<ChatMessageResponse>;
