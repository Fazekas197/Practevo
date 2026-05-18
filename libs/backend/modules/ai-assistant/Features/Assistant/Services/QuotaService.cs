using Backend.Modules.AiAssistant.Features.Assistant.Entities;
using Backend.Modules.AiAssistant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.AiAssistant.Features.Assistant.Services;

public record QuotaCheckResult(
    bool Allowed,
    string? RejectionReason,
    int MessagesRemaining,
    int TokensRemaining,
    DateTime WindowResetUtc);

public class QuotaService(AiAssistantDbContext dbContext)
{
    private const int MessageLimit = 25;
    private const int TokenLimit = 40_000;
    private static readonly TimeSpan WindowDuration = TimeSpan.FromHours(6);

    public async Task<QuotaCheckResult> CheckAsync(Guid userId, CancellationToken ct)
    {
        var quota = await GetOrCreateAsync(userId, ct);

        var messagesRemaining = Math.Max(0, MessageLimit - quota.MessagesUsed);
        var tokensRemaining = Math.Max(0, TokenLimit - quota.TokensUsed);
        var windowResetUtc = quota.WindowStart.Add(WindowDuration);

        if (quota.MessagesUsed >= MessageLimit)
        {
            return new QuotaCheckResult(false, "You have reached the message limit for this 6-hour window.",
                0, tokensRemaining, windowResetUtc);
        }

        if (quota.TokensUsed >= TokenLimit)
        {
            return new QuotaCheckResult(false, "You have reached the token limit for this 6-hour window.",
                messagesRemaining, 0, windowResetUtc);
        }

        return new QuotaCheckResult(true, null, messagesRemaining, tokensRemaining, windowResetUtc);
    }

    public async Task ConsumeAsync(Guid userId, int tokensUsed, CancellationToken ct)
    {
        var quota = await GetOrCreateAsync(userId, ct);

        quota.MessagesUsed += 1;
        quota.TokensUsed += tokensUsed;
        quota.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(ct);
    }

    private async Task<UserAiQuota> GetOrCreateAsync(Guid userId, CancellationToken ct)
    {
        var quota = await dbContext.UserAiQuotas.FirstOrDefaultAsync(q => q.UserId == userId, ct);
        var now = DateTime.UtcNow;

        if (quota == null)
        {
            quota = new UserAiQuota
            {
                UserId = userId,
                MessagesUsed = 0,
                TokensUsed = 0,
                WindowStart = now,
                UpdatedAt = now
            };
            dbContext.UserAiQuotas.Add(quota);
            await dbContext.SaveChangesAsync(ct);
        }
        else if (now - quota.WindowStart >= WindowDuration)
        {
            quota.MessagesUsed = 0;
            quota.TokensUsed = 0;
            quota.WindowStart = now;
            quota.UpdatedAt = now;
            await dbContext.SaveChangesAsync(ct);
        }

        return quota;
    }
}
