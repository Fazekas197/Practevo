using Backend.Modules.AiAssistant.Features.Assistant.Entities;
using Backend.Modules.AiAssistant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Backend.Modules.AiAssistant.Features.Assistant.Services;

public class QuotaOptions
{
    public const string SectionName = "AiAssistant:Quota";

    public int MessageLimit { get; set; } = 25;
    public int TokenLimit { get; set; } = 40_000;
    public double WindowDurationHours { get; set; } = 6;
}

public record QuotaCheckResult(
    bool Allowed,
    string? RejectionReason,
    int MessagesRemaining,
    int TokensRemaining,
    DateTime WindowResetUtc);

public class QuotaService(AiAssistantDbContext dbContext, IOptions<QuotaOptions> quotaOptions)
{
    private readonly QuotaOptions _limits = quotaOptions.Value;

    public async Task<QuotaCheckResult> CheckAsync(Guid userId, CancellationToken ct)
    {
        var quota = await GetOrCreateAsync(userId, ct);
        var windowDuration = TimeSpan.FromHours(_limits.WindowDurationHours);

        var messagesRemaining = Math.Max(0, _limits.MessageLimit - quota.MessagesUsed);
        var tokensRemaining = Math.Max(0, _limits.TokenLimit - quota.TokensUsed);
        var windowResetUtc = quota.WindowStart.Add(windowDuration);

        if (quota.MessagesUsed >= _limits.MessageLimit)
        {
            return new QuotaCheckResult(false, "You have reached the message limit for this 6-hour window.",
                0, tokensRemaining, windowResetUtc);
        }

        if (quota.TokensUsed >= _limits.TokenLimit)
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
        var windowDuration = TimeSpan.FromHours(_limits.WindowDurationHours);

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
        else if (now - quota.WindowStart >= windowDuration)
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
