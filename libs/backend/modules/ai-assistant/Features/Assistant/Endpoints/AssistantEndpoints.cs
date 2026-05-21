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

        // --- GET /assistant/quota — get remaining messages and tokens ---
        group.MapGet("/quota", async (
            ClaimsPrincipal user,
            [FromServices] QuotaService quotaService,
            CancellationToken ct) =>
        {
            var userId = user.GetUserId();
            var quota = await quotaService.CheckAsync(userId, ct);

            return Results.Ok(new
            {
                quota.MessagesRemaining,
                quota.TokensRemaining,
                quota.WindowResetUtc
            });
        });

        // --- GET /sessions — list all sessions for the authenticated user ---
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
                        .OrderBy(m => m.Id)
                        .Select(m => new MessageDto(m.Id, m.Message, m.Role, m.AgentType, m.CreatedAt))
                        .ToList()
                )).ToList();

            return Results.Ok(sessions);
        });

        group.MapDelete("/sessions/{sessionId}", async (ClaimsPrincipal user,
            [FromServices] AiAssistantDbContext dbContext,
            long sessionId) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            try
            {
                var rowsDeleted = await dbContext.ChatSessions
                    .Where(x => x.Id == sessionId && x.UserId == userId)
                    .ExecuteDeleteAsync();

                return rowsDeleted == 0 ? Results.NotFound() : Results.NoContent();
            }
            catch (Exception)
            {
                return Results.StatusCode(500);
            }
        });

        // --- POST /sessions — create an empty session, returns immediately ---
        group.MapPost("/sessions", async (
            ClaimsPrincipal user,
            [FromServices] AiAssistantDbContext dbContext,
            CancellationToken ct) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            var session = new ChatSession
            {
                UserId = userId,
                Title = "New conversation"
            };

            dbContext.ChatSessions.Add(session);
            await dbContext.SaveChangesAsync(ct);

            return Results.Ok(new { sessionId = session.Id });
        });

        // --- POST /chat — send a message to an existing session ---
        group.MapPost("/chat", async (
            [FromBody] ChatRequest request,
            ClaimsPrincipal user,
            [FromServices] OpenRouterService openRouter,
            [FromServices] AiAssistantDbContext dbContext,
            [FromServices] QuotaService quotaService,
            [FromServices] AgentRegistry agentRegistry,
            CancellationToken ct) =>
        {
            var userId = user.GetUserId();

            var quota = await quotaService.CheckAsync(userId, ct);
            if (!quota.Allowed)
            {
                return Results.Json(new { message = quota.RejectionReason, windowResetUtc = quota.WindowResetUtc },
                    statusCode: 429);
            }

            // Session must already exist (created via POST /sessions)
            var session = await dbContext.ChatSessions
                .Include(s => s.Messages)
                .FirstOrDefaultAsync(s => s.Id == request.SessionId, ct);

            if (session == null || session.UserId != userId)
            {
                return Results.NotFound(new { Message = "Session not found." });
            }

            // Build conversation history from existing messages
            var history = session.Messages
                .OrderBy(m => m.Id)
                .Select(m => new OpenRouterMessage
                {
                    Role = m.Role,
                    Content = m.Message
                })
                .ToList();

            // Update session title on first user message
            if (session.Messages.All(m => m.Role != "user"))
            {
                session.Title = request.Message.Length > 50
                    ? request.Message[..50].TrimEnd() + "..."
                    : request.Message;
            }

            // Save user message first — gets its own timestamp
            var userMessage = new ChatMessage
            {
                Session = session,
                Message = request.Message,
                Role = "user",
                AgentType = null
            };
            dbContext.ChatMessages.Add(userMessage);
            await dbContext.SaveChangesAsync(ct);

            // --- Intent classification: skip router if AgentType is already provided ---
            AgentType agentType;

            if (request.AgentType.HasValue)
            {
                agentType = request.AgentType.Value;
                Console.WriteLine($"[Router] AgentType provided directly: {agentType}");
            }
            else
            {
                var routerPrompt = agentRegistry.Router.SystemPrompt
                    .Replace("{VALID_AGENTS}", string.Join(", ", Enum.GetNames<AgentType>()));

                // Pass the last 4 messages to the router so it has context of the conversation
                var recentHistory = history.TakeLast(4);

                var routerResult = await openRouter.ChatAsync(
                    agentRegistry.Router.ToRequest(request.Message, routerPrompt, recentHistory), ct);

                Console.WriteLine($"[Router] Raw reply: \"{routerResult.Reply}\"");

                if (!Enum.TryParse(routerResult.Reply?.Trim(), ignoreCase: true, out agentType))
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
            var agent = agentRegistry.Agents[agentType];
            var result = await openRouter.ChatAsync(agent.ToRequest(request.Message, null, history.TakeLast(10)), ct);

            // Save assistant message — separate SaveChanges, later timestamp
            var assistantMessage = new ChatMessage
            {
                Session = session,
                Message = result.Reply ?? string.Empty,
                Role = "assistant",
                AgentType = agentType
            };
            dbContext.ChatMessages.Add(assistantMessage);
            await dbContext.SaveChangesAsync(ct);

            await quotaService.ConsumeAsync(userId, result.TotalTokens, ct);

            return Results.Ok(new ChatResponse(session.Id, result.Reply ?? string.Empty, agentType));
        });
    }
}
