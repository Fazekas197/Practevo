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
            var request = new OpenRouterRequest
            {
                Model = "nvidia/nemotron-3-super-120b-a12b:free",
                Messages =
                [
                    new OpenRouterMessage { Role = "system", Content = "You are a helpful AI assistant." },
                    new OpenRouterMessage { Role = "user", Content = message }
                ]
            };

            var reply = await openRouter.ChatAsync(request);

            return Results.Ok(new { Response = reply });
        });
    }
}
