using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Backend.Modules.AiAssistant.Features.Assistant.Endpoints;

public static class AssistantEndpoints
{
    public static void MapAssistantEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/assistant");

        group.MapGet("/ping", () => Results.Ok("AI Assistant is online!"));
    }
}
