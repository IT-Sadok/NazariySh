using BudgetAgent.Application.Features.Chat.Commands.AskAgent;
using BudgetAgent.Application.Models.Chat;
using CompanyManagement.Common.Mediator;

namespace BudgetAgent.Api.Endpoints;

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("chat")
            .WithTags("Chat");

        group.MapPost("", async (ChatMessageRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var response = await sender.SendAsync<AskAgentCommand, ChatMessageResponse>(new AskAgentCommand(request), cancellationToken);
            return TypedResults.Ok(response);
        });
    }
}
