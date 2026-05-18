using System.Security.Claims;
using Backend.Modules.AiAssistant.Features.Assistant.DTOs;
using Backend.Modules.AiAssistant.Features.Assistant.Entities;
using Backend.Modules.AiAssistant.Features.Assistant.Services;
using Backend.Modules.AiAssistant.Infrastructure;
using Backend.Modules.AiAssistant.Infrastructure.Data;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.AiAssistant.Features.Assistant.Endpoints;

public static class AssistantEndpoints
{
    public static void MapAssistantEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/assistant").RequireAuthorization();

        group.MapGet("/sessions", async (
            ClaimsPrincipal user,
            [FromServices] AiAssistantDbContext dbContext) =>
        {
            var userId = user.GetUserId();

            var sessions = (await dbContext.ChatSessions
                    .Where(s => s.UserId == userId)
                    .OrderByDescending(s => s.CreatedAt)
                    .Include(s => s.Messages)
                    .ToListAsync())
                .Select(s => new SessionDto(
                    s.Id,
                    s.Title,
                    s.CreatedAt,
                    s.Messages
                        .OrderBy(m => m.CreatedAt)
                        .Select(m => new MessageDto(m.Id, m.Message, m.Role, m.AgentType, m.CreatedAt))
                        .ToList()
                )).ToList();

            return Results.Ok(sessions);
        });

        group.MapPost("/chat", async (
            [FromBody] ChatRequest request,
            ClaimsPrincipal user,
            [FromServices] OpenRouterService openRouter,
            [FromServices] AiAssistantDbContext dbContext) =>
        {
            var userId = user.GetUserId();

            ChatSession? session;
            List<OpenRouterMessage> history = [];

            if (request.SessionId.HasValue)
            {
                session = await dbContext.ChatSessions
                    .Include(s => s.Messages)
                    .FirstOrDefaultAsync(s => s.Id == request.SessionId.Value);

                if (session == null || session.UserId != userId)
                {
                    return Results.NotFound(new { Message = "Session not found." });
                }

                history = session.Messages
                    .OrderBy(m => m.CreatedAt)
                    .Select(m => new OpenRouterMessage
                    {
                        Role = m.Role,
                        Content = m.Message
                    })
                    .ToList();
            }
            else
            {
                var titleWords = request.Message.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(3);
                var title = string.Join(" ", titleWords) + "...";

                session = new ChatSession
                {
                    UserId = userId,
                    Title = title
                };
                dbContext.ChatSessions.Add(session);
            }

            // --- Intent classification: skip router if AgentType is already provided ---
            AgentType agentType;

            if (request.AgentType.HasValue)
            {
                agentType = request.AgentType.Value;
                Console.WriteLine($"[Router] AgentType provided directly: {agentType}");
            }
            else
            {
                var routerPrompt = AgentRegistry.Router.SystemPrompt
                    .Replace("{VALID_AGENTS}", string.Join(", ", Enum.GetNames<AgentType>()));

                var routerReply = await openRouter.ChatAsync(
                    AgentRegistry.Router.ToRequest(request.Message, routerPrompt));

                Console.WriteLine($"[Router] Raw reply: \"{routerReply}\"");

                if (!Enum.TryParse(routerReply?.Trim(), ignoreCase: true, out agentType))
                {
                    agentType = AgentType.Teacher;
                    Console.WriteLine($"[Router] Parse failed — defaulting to {agentType}");
                }
                else
                {
                    Console.WriteLine($"[Router] Resolved to {agentType}");
                }
            }

            // --- Main agent call ---
            var agent = AgentRegistry.Agents[agentType];
            var reply = await openRouter.ChatAsync(agent.ToRequest(request.Message, null, history));

            // --- Save messages ---
            var userMessage = new ChatMessage
            {
                Session = session,
                Message = request.Message,
                Role = "user",
                AgentType = null
            };

            var assistantMessage = new ChatMessage
            {
                Session = session,
                Message = reply ?? string.Empty,
                Role = "assistant",
                AgentType = agentType
            };

            dbContext.ChatMessages.Add(userMessage);
            dbContext.ChatMessages.Add(assistantMessage);

            await dbContext.SaveChangesAsync();

            return Results.Ok(new ChatResponse(session.Id, reply ?? string.Empty, agentType));
        });
    }
}
