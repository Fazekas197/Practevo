using System.Security.Claims;
using Backend.Modules.Analytics.Features.PlanAnalytics.DTOs;
using Backend.Modules.Analytics.Infrastructure.Data;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Analytics.Features.PlanAnalytics.Endpoints;

public static class AnalyticsEndpoints
{
    public static void MapAnalyticsEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/analytics").RequireAuthorization();

        // GET PLAN ANALYTICS
        group.MapGet("/plans/{planId}", async (long planId, AnalyticsDbContext db, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            var analytics = await db.PlanAnalytics
                .FirstOrDefaultAsync(pa => pa.PlanId == planId);

            if (analytics == null) return Results.NotFound("No analytics found for this plan");

            var avgDuration = analytics.SessionCount > 0
                ? analytics.TotalPracticeTime / analytics.SessionCount
                : 0;

            var response = new PlanAnalyticsResponseDto
            {
                PlanId = analytics.PlanId,
                TotalPracticeTime = analytics.TotalPracticeTime,
                SessionCount = analytics.SessionCount,
                AverageSessionDuration = Math.Round(avgDuration, 1),
                ObjectivesCompleted = analytics.ObjectivesCompleted,
                ObjectivesTotal = analytics.ObjectivesTotal,
                TimeByStudyArea = analytics.TimeByStudyArea,
                TimeByJournalType = analytics.TimeByJournalType,
                SessionsByWeek = analytics.SessionsByWeek,
            };

            return Results.Ok(response);
        });
    }
}
