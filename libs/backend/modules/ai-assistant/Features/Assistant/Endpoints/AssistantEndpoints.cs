using Backend.Modules.AiAssistant.Features.Assistant.Services;
using Backend.Modules.AiAssistant.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.AiAssistant.Features.Assistant.Endpoints;

public static class AssistantEndpoints
{
    public static void MapAssistantEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/assistant");

        group.MapGet("/ping", () => Results.Ok(AgentRegistry.Agents[AgentType.Teacher].ModelId));

        group.MapPost("/chat", async ([FromBody] string message, [FromServices] OpenRouterService openRouter) =>
        {
            // --- Intent classification via Router agent ---
            var routerPrompt = AgentRegistry.Router.SystemPrompt
                .Replace("{VALID_AGENTS}", string.Join(", ", Enum.GetNames<AgentType>()));

            var routerReply = await openRouter.ChatAsync(
                AgentRegistry.Router.ToRequest(message, routerPrompt));

            Console.WriteLine($"[Router] Raw reply: \"{routerReply}\"");

            if (!Enum.TryParse<AgentType>(routerReply?.Trim(), ignoreCase: true, out var agentType))
            {
                agentType = AgentType.Teacher;
                Console.WriteLine($"[Router] Parse failed — defaulting to {agentType}");
            }
            else
            {
                Console.WriteLine($"[Router] Resolved to {agentType}");
            }

            // --- Main agent call ---
            var agent = AgentRegistry.Agents[agentType];
            var reply = await openRouter.ChatAsync(agent.ToRequest(message));

            return Results.Ok(new { Response = reply });
        });
    }
}
