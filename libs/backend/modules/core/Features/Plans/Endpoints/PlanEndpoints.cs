using System.Security.Claims;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Backend.Modules.Core.Features.Plans.DTOs;
using Backend.Modules.Core.Infrastructure.Data;

namespace Backend.Modules.Core.Features.Plans.Endpoints;

public static class PlanEndpoints
{
    public static void MapPlanEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/plan").RequireAuthorization();

        group.MapPost("/", async (CreatePlanDto dto, ClaimsPrincipal user, CoreDbContext db) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            var strategy = db.Database.CreateExecutionStrategy();

            var result = await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync();

                try
                {
                    var plan = new Plan
                    {
                        UserId = userId,
                        InstrumentId = dto.InstrumentId,
                        StartDate = dto.StartDate,
                        EndDate = dto.EndDate,
                    };

                    db.Plans.Add(plan);
                    await db.SaveChangesAsync();

                    if (dto.Objectives.Count != 0)
                    {
                        var objectives = dto.Objectives.Select((objectiveContent) => new PlanObjective
                        {
                            PlanId = plan.Id,
                            Objective = objectiveContent,
                        }).ToList();

                        db.PlanObjectives.AddRange(objectives);
                    }

                    if (dto.StudyAreaIds.Count != 0)
                    {
                        var studyAreas = dto.StudyAreaIds.Select((studyAreaId) => new PlanArea
                        {
                            PlanId = plan.Id,
                            StudyAreaId = studyAreaId
                        }).ToList();

                        db.PlanAreas.AddRange(studyAreas);
                    }

                    await db.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return plan;
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });

            return Results.Created($"/api/v1/plan/{result.Id}", new
            {
                Message = "Plan created successfully!",
                PlanId = result.Id
            });
        });
    }
}
