using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using OpenAI;
using OpenAI.Chat;

namespace Backend.Modules.AiAssistant.Features.Assistant.Endpoints;

public static class AssistantEndpoints
{
    public static void MapAssistantEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/assistant");

        group.MapGet("/ping", () => Results.Ok("AI Assistant is online!"));

        group.MapPost("/chat", async ([FromBody] string message, [FromServices] OpenAIClient openAiClient) =>
        {
            // Fallback model if not provided
            const string modelId = "nvidia/nemotron-3-super-120b-a12b:free";

            // Create client for specific model
            var chatClient = openAiClient.GetChatClient(modelId);

            // Construct messages dynamically
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("You are a helpful AI assistant."),
                new UserChatMessage(message)
            };

            ChatCompletion completion = await chatClient.CompleteChatAsync(messages);

            return Results.Ok(new
            {
                Response = completion.Content[0].Text
            });
        });
    }
}
