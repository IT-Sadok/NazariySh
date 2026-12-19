using BudgetAgent.Application.Models.Chat;
using CompanyManagement.Common.Messaging;

namespace BudgetAgent.Application.Features.Chat.Commands.AskAgent;

public record AskAgentCommand(ChatRequest Request) : ICommand<ChatResponse>;
