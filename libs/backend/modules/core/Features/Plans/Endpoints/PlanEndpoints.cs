using System.Security.Claims;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Modules.Core.Features.Plans.DTOs;
using Backend.Modules.Core.Features.Exercises.DTOs;
using Backend.Modules.Core.Infrastructure.Data;
using MediatR;


namespace Backend.Modules.Core.Features.Plans.Endpoints;

public static class PlanEndpoints
{
    public static void MapPlanEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/plan").RequireAuthorization();

        // ADD PLAN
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
                        StartDate = DateTime.SpecifyKind(dto.StartDate, DateTimeKind.Utc),
                        EndDate = DateTime.SpecifyKind(dto.EndDate, DateTimeKind.Utc),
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

                    var createdPlan = await db.Plans
                        .Include(p => p.PlanObjectives)
                        .Include(p => p.Instrument)
                        .Include(p => p.PlanAreas)
                        .ThenInclude(pa => pa.StudyArea)
                        .FirstAsync(p => p.Id == plan.Id);

                    return new PlanResponseDto
                    {
                        Id = createdPlan.Id,
                        StartDate = createdPlan.StartDate,
                        EndDate = createdPlan.EndDate,
                        FinishDate = createdPlan.FinishDate,
                        IsCompleted = createdPlan.IsCompleted,
                        Instrument = new InstrumentResponseDto
                        {
                            Id = createdPlan.Instrument.Id,
                            Name = createdPlan.Instrument.Name,
                        },
                        StudyAreas = createdPlan.PlanAreas.Select(pa => new StudyAreaResponseDto
                        {
                            Id = pa.StudyArea.Id,
                            Name = pa.StudyArea.Name,
                        }).ToList(),
                        Objectives = createdPlan.PlanObjectives.Select(o => new PlanObjectiveResponseDto
                        {
                            Id = o.Id,
                            Objective = o.Objective,
                            IsCompleted = o.IsCompleted,
                        }).ToList(),
                    };
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });

            return Results.Created($"/api/v1/plan/{result.Id}", result);
        });

        // GET USER PLANS
        group.MapGet("/", async (ClaimsPrincipal user, CoreDbContext db) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            var plans = await db.Plans
                .Include(p => p.PlanObjectives)
                .Include(p => p.Instrument)
                .Include(p => p.PlanAreas)
                .ThenInclude(pa => pa.StudyArea)
                .Where(p => p.UserId == userId)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            var response = plans.Select(p => new PlanResponseDto
            {
                Id = p.Id,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                FinishDate = p.FinishDate,
                IsCompleted = p.IsCompleted,
                Instrument = new InstrumentResponseDto
                {
                    Id = p.Instrument.Id,
                    Name = p.Instrument.Name,
                },
                StudyAreas = p.PlanAreas.Select(pa => new StudyAreaResponseDto
                {
                    Id = pa.StudyArea.Id,
                    Name = pa.StudyArea.Name,
                }).ToList(),
                Objectives = p.PlanObjectives.Select(o => new PlanObjectiveResponseDto
                {
                    Id = o.Id,
                    Objective = o.Objective,
                    IsCompleted = o.IsCompleted,
                }).ToList(),
            }).ToList();

            return Results.Ok(response);
        });

        // DELETE PLAN BY ID
        group.MapDelete("/{planId}", async (long planId, CoreDbContext db, ClaimsPrincipal user) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            try
            {
                var rowsDeleted = await db.Plans.Where(p => p.Id == planId && p.UserId == userId).ExecuteDeleteAsync();

                return rowsDeleted > 0 ? Results.Ok("Plan deleted successfully") : Results.NotFound("Plan not found");
            }
            catch (Exception)
            {
                return Results.StatusCode(500);
            }
        });

        // UPDATE PLAN BY ID
        group.MapPut("/{planId}", async (long planId, CoreDbContext db, ClaimsPrincipal user, CreatePlanDto dto) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            var strategy = db.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync();

                try
                {
                    var plan = await db.Plans
                        .Include(p => p.PlanObjectives)
                        .Include(p => p.PlanAreas)
                        .FirstOrDefaultAsync(p => p.Id == planId && p.UserId == userId);

                    if (plan == null) return Results.NotFound("Plan not found");

                    // Update scalar fields
                    plan.InstrumentId = dto.InstrumentId;
                    plan.StartDate = DateTime.SpecifyKind(dto.StartDate, DateTimeKind.Utc);
                    plan.EndDate = DateTime.SpecifyKind(dto.EndDate, DateTimeKind.Utc);

                    // Replace objectives: remove old, add new
                    db.PlanObjectives.RemoveRange(plan.PlanObjectives);
                    if (dto.Objectives.Count != 0)
                    {
                        var newObjectives = dto.Objectives.Select(obj => new PlanObjective
                        {
                            PlanId = plan.Id,
                            Objective = obj,
                        }).ToList();
                        db.PlanObjectives.AddRange(newObjectives);
                    }

                    // Replace study areas: remove old, add new
                    db.PlanAreas.RemoveRange(plan.PlanAreas);
                    if (dto.StudyAreaIds.Count != 0)
                    {
                        var newAreas = dto.StudyAreaIds.Select(areaId => new PlanArea
                        {
                            PlanId = plan.Id,
                            StudyAreaId = areaId,
                        }).ToList();
                        db.PlanAreas.AddRange(newAreas);
                    }

                    await db.SaveChangesAsync();
                    await transaction.CommitAsync();

                    var updatedPlan = await db.Plans
                        .Include(p => p.PlanObjectives)
                        .Include(p => p.Instrument)
                        .Include(p => p.PlanAreas)
                        .ThenInclude(pa => pa.StudyArea)
                        .FirstAsync(p => p.Id == plan.Id);

                    var responseDto = new PlanResponseDto
                    {
                        Id = updatedPlan.Id,
                        StartDate = updatedPlan.StartDate,
                        EndDate = updatedPlan.EndDate,
                        FinishDate = updatedPlan.FinishDate,
                        IsCompleted = updatedPlan.IsCompleted,
                        Instrument = new InstrumentResponseDto
                        {
                            Id = updatedPlan.Instrument.Id,
                            Name = updatedPlan.Instrument.Name,
                        },
                        StudyAreas = updatedPlan.PlanAreas.Select(pa => new StudyAreaResponseDto
                        {
                            Id = pa.StudyArea.Id,
                            Name = pa.StudyArea.Name,
                        }).ToList(),
                        Objectives = updatedPlan.PlanObjectives.Select(o => new PlanObjectiveResponseDto
                        {
                            Id = o.Id,
                            Objective = o.Objective,
                            IsCompleted = o.IsCompleted,
                        }).ToList(),
                    };

                    return Results.Ok(responseDto);
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    return Results.StatusCode(500);
                }
            });
        });

        // MARK PLAN COMPLETED
        group.MapPut("/{planId}/complete", async (long planId, CoreDbContext db, ClaimsPrincipal user, IPublisher publisher) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            try
            {
                var plan = await db.Plans.FirstOrDefaultAsync(p => p.Id == planId && p.UserId == userId);
                if (plan == null) return Results.NotFound("Plan not found");

                plan.IsCompleted = !plan.IsCompleted;
                if (plan.IsCompleted) plan.FinishDate = DateTime.UtcNow;
                else plan.FinishDate = null;
                await db.SaveChangesAsync();

                if (plan.IsCompleted)
                {
                    // Load all journals with their exercises for this plan
                    var journals = await db.Journals
                        .Where(j => j.PlanId == planId)
                        .Include(j => j.JournalExercises)
                        .ToListAsync();

                    // Build journal entries for event
                    var journalEntries = journals.Select(j => new Shared.Events.JournalEntry(
                        j.Id, j.Type.ToString(), j.CreatedAt, j.TotalTime
                    )).ToList();

                    // Build journal exercise entries for event
                    var journalExerciseEntries = journals
                        .SelectMany(j => j.JournalExercises)
                        .Select(je => new Shared.Events.JournalExerciseEntry(
                            je.JournalId, je.ExerciseId, je.StudyTime
                        )).ToList();

                    // Get distinct exercise IDs that have a value
                    var exerciseIds = journals
                        .SelectMany(j => j.JournalExercises)
                        .Where(je => je.ExerciseId.HasValue)
                        .Select(je => je.ExerciseId!.Value)
                        .Distinct()
                        .ToList();

                    // Load exercise → study area mappings
                    var exerciseStudyAreas = await db.Exercises
                        .Where(e => exerciseIds.Contains(e.Id))
                        .Include(e => e.StudyArea)
                        .Select(e => new Shared.Events.ExerciseStudyAreaMapping(
                            e.Id, e.StudyAreaId, e.StudyArea.Name
                        ))
                        .ToListAsync();

                    // Count objectives
                    var objectivesTotal = await db.PlanObjectives.CountAsync(o => o.PlanId == planId);
                    var objectivesCompleted = await db.PlanObjectives.CountAsync(o => o.PlanId == planId && o.IsCompleted);

                    await publisher.Publish(new Shared.Events.PlanCompletedEvent(
                        planId, journalEntries, journalExerciseEntries, exerciseStudyAreas,
                        objectivesCompleted, objectivesTotal
                    ));
                }
                else
                {
                    await publisher.Publish(new Shared.Events.PlanUncompletedEvent(planId));
                }

                return Results.Ok($"Plan marked as {plan.IsCompleted} successfully");
            }
            catch (Exception)
            {
                return Results.StatusCode(500);
            }
        });

        // DELETE OBJECTIVE BY PLAN ID AND OBJECTIVE ID
        group.MapDelete("/{planId}/{objectiveId}", async (long planId, long objectiveId, CoreDbContext db) =>
        {
            try
            {
                var rowsDeleted = await db.PlanObjectives.Where(p =>
                    p.Id == objectiveId && p.PlanId == planId).ExecuteDeleteAsync();


                return rowsDeleted > 0
                    ? Results.Ok("Objective deleted successfully")
                    : Results.NotFound("Objective not found");
            }
            catch (Exception)
            {
                return Results.StatusCode(500);
            }
        });

        // MARK OBJECTIVE AS COMPLETED
        group.MapPut("/{planId}/objective/{objectiveId}/complete",
            async (long planId, long objectiveId, CoreDbContext db) =>
            {
                try
                {
                    var objective = await db.PlanObjectives.FirstOrDefaultAsync(p =>
                        p.Id == objectiveId && p.PlanId == planId);

                    if (objective == null) return Results.NotFound("Objective not found");

                    objective.IsCompleted = !objective.IsCompleted;
                    await db.SaveChangesAsync();

                    return Results.Ok("Objective marked as completed successfully");
                }
                catch (Exception)
                {
                    return Results.StatusCode(500);
                }
            });

        // ADD NEW OBJECTIVE
        group.MapPost("/{planId}/objectives",
            async (long planId, [FromBody] List<string> objectives, CoreDbContext db) =>
            {
                try
                {
                    var plan = await db.Plans.FirstOrDefaultAsync(p => p.Id == planId);
                    if (plan == null) return Results.NotFound("Plan not found");

                    if (objectives.Count == 0) return Results.BadRequest("At least one objective must be provided.");

                    var newObjectives = objectives.Select(obj => new PlanObjective
                    {
                        PlanId = planId,
                        Objective = obj
                    }).ToList();

                    // Use AddRange to insert them all in a single database transaction
                    db.PlanObjectives.AddRange(newObjectives);
                    await db.SaveChangesAsync();

                    var responseDto = newObjectives.Select(o => new PlanObjectiveResponseDto
                    {
                        Id = o.Id,
                        Objective = o.Objective,
                        IsCompleted = o.IsCompleted
                    }).ToList();

                    return Results.Ok(responseDto);
                }
                catch (Exception)
                {
                    return Results.StatusCode(500);
                }
            });
    }
}
