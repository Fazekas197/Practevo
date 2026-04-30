using System.Security.Claims;
using Backend.Modules.Core.Features.Journals.DTOs;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Backend.Modules.Core.Infrastructure.Data;


namespace Backend.Modules.Core.Features.Journals.Endpoints;

public static class JournalEndpoints
{
    public static void MapJournalEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/journal").RequireAuthorization();

        // CREATE JOURNAL
        group.MapPost("/", async (CreateJournalDto dto, ClaimsPrincipal user, CoreDbContext db) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            try
            {
                var journal = new Journal()
                {
                    PlanId = dto.PlanId,
                    Type = dto.JournalType,
                };

                db.Journals.Add(journal);
                await db.SaveChangesAsync();

                return Results.Created($"/api/v1/journal/{journal.Id}", new
                {
                    Message = "Journal created successfully!",
                    JournalId = journal.Id
                });
            }
            catch (Exception)
            {
                return Results.StatusCode(500);
            }
        });

        // DELETE JOURNAL BY ID
        group.MapDelete("/{journalId}", async (long journalId, ClaimsPrincipal user, CoreDbContext db) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            try
            {
                var journal =
                    await db.Journals.Include(j => j.Plan)
                        .FirstOrDefaultAsync(j => j.Id == journalId && j.Plan.UserId == userId);

                if (journal == null) return Results.NotFound("Journal not found");

                db.Journals.Remove(journal);
                await db.SaveChangesAsync();

                return Results.Ok("Journal deleted successfully");
            }
            catch (Exception)
            {
                return Results.StatusCode(500);
            }
        });

        // ADD JOURNAL EXERCISE
        group.MapPost("/{journalId}/exercise",
            async (long journalId, CreateJournalExerciseDto dto, ClaimsPrincipal user, CoreDbContext db) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty) return Results.Unauthorized();

                var strategy = db.Database.CreateExecutionStrategy();

                return await strategy.ExecuteAsync(async () =>
                {
                    await using var transaction = await db.Database.BeginTransactionAsync();

                    try
                    {
                        var journal = await db.Journals
                            .Include(j => j.Plan)
                            .FirstOrDefaultAsync(j => j.Id == journalId && j.Plan.UserId == userId);

                        if (journal == null) return Results.NotFound("Journal not found");

                        // Validate: custom exercise requires a name
                        if (dto.ExerciseId == null && string.IsNullOrWhiteSpace(dto.Name))
                            return Results.BadRequest("Name is required when no exercise_id is provided");

                        var journalExercise = new JournalExercise
                        {
                            JournalId = journal.Id,
                            ExerciseId = dto.ExerciseId,
                            Name = dto.Name,
                            Description = dto.Description,
                            StudyTime = dto.StudyTime,
                            Bpm = dto.Bpm,
                            Notes = dto.Notes,
                        };

                        db.JournalExercises.Add(journalExercise);
                        journal.TotalTime += dto.StudyTime;
                        await db.SaveChangesAsync();
                        await transaction.CommitAsync();

                        return Results.Created($"/api/v1/journal/{journalId}/exercise/{journalExercise.Id}", new
                        {
                            Message = "Journal exercise created successfully!",
                            JournalExerciseId = journalExercise.Id
                        });
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        return Results.StatusCode(500);
                    }
                });
            }
        );

        // DELETE JOURNAL EXERCISE BY ID
        group.MapDelete("/{journalId}/exercise/{journalExerciseId}",
            async (long journalExerciseId, ClaimsPrincipal user, CoreDbContext db) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty) return Results.Unauthorized();

                try
                {
                    var journalExercise = await db.JournalExercises
                        .Include(je => je.Journal)
                        .ThenInclude(j => j.Plan)
                        .FirstOrDefaultAsync(je => je.Id == journalExerciseId && je.Journal.Plan.UserId == userId);

                    if (journalExercise == null) return Results.NotFound("Journal exercise not found");

                    db.JournalExercises.Remove(journalExercise);
                    journalExercise.Journal.TotalTime -= journalExercise.StudyTime;
                    await db.SaveChangesAsync();

                    return Results.Ok("Journal exercise deleted successfully");
                }
                catch (Exception)
                {
                    return Results.StatusCode(500);
                }
            }
        );
    }
}
