using System.Security.Claims;
using Backend.Modules.Core.Features.Journals.DTOs;
using Backend.Modules.Core.Features.Plans.DTOs;
using Backend.Modules.Core.Infrastructure.Data;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Core.Features.Journals.Endpoints;

public static class JournalEndpoints
{
    public static void MapJournalEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/journal").RequireAuthorization();

        // CREATE JOURNAL
        group.MapPost(
            "/",
            async (CreateJournalDto dto, ClaimsPrincipal user, CoreDbContext db) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty)
                    return Results.Unauthorized();

                try
                {
                    var journal = new Journal() { PlanId = dto.PlanId, Type = dto.JournalType };

                    db.Journals.Add(journal);
                    await db.SaveChangesAsync();

                    var createdJournal = await db
                        .Journals.Include(j => j.Plan)
                            .ThenInclude(p => p.Instrument)
                        .Include(j => j.JournalExercises)
                        .FirstAsync(j => j.Id == journal.Id);

                    var response = new JournalResponseDto
                    {
                        Id = createdJournal.Id,
                        JournalType = createdJournal.Type,
                        TotalTime = createdJournal.TotalTime,
                        CreatedAt = createdJournal.CreatedAt,
                        InstrumentName = createdJournal.Plan.Instrument.Name,
                        PlanId = createdJournal.PlanId,
                        JournalExercises = [],
                    };

                    return Results.Created($"/api/v1/journal/{journal.Id}", response);
                }
                catch (Exception)
                {
                    return Results.StatusCode(500);
                }
            }
        );

        // DELETE JOURNAL BY ID
        group.MapDelete(
            "/{journalId}",
            async (long journalId, ClaimsPrincipal user, CoreDbContext db) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty)
                    return Results.Unauthorized();

                try
                {
                    var journal = await db
                        .Journals.Include(j => j.Plan)
                        .FirstOrDefaultAsync(j => j.Id == journalId && j.Plan.UserId == userId);

                    if (journal == null)
                        return Results.NotFound("Journal not found");

                    db.Journals.Remove(journal);
                    await db.SaveChangesAsync();

                    return Results.Ok("Journal deleted successfully");
                }
                catch (Exception)
                {
                    return Results.StatusCode(500);
                }
            }
        );

        // ADD JOURNAL EXERCISE
        group.MapPost(
            "/{journalId}/exercise",
            async (
                long journalId,
                JournalExerciseDto dto,
                ClaimsPrincipal user,
                CoreDbContext db
            ) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty)
                    return Results.Unauthorized();

                var strategy = db.Database.CreateExecutionStrategy();

                return await strategy.ExecuteAsync(async () =>
                {
                    await using var transaction = await db.Database.BeginTransactionAsync();

                    try
                    {
                        var journal = await db
                            .Journals.Include(j => j.Plan)
                            .FirstOrDefaultAsync(j => j.Id == journalId && j.Plan.UserId == userId);

                        if (journal == null)
                            return Results.NotFound("Journal not found");

                        // Validate: custom exercise requires a name
                        if (dto.ExerciseId == null && string.IsNullOrWhiteSpace(dto.Name))
                            return Results.BadRequest(
                                "Name is required when no exercise_id is provided"
                            );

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

                        var createdExercise = await db
                            .JournalExercises.Include(je => je.Exercise)
                            .FirstAsync(je => je.Id == journalExercise.Id);

                        var exerciseResponse = new JournalExerciseDto
                        {
                            Id = createdExercise.Id,
                            ExerciseId = createdExercise.ExerciseId,
                            Name = createdExercise.Name ?? createdExercise.Exercise?.Name,
                            Description =
                                createdExercise.Description
                                ?? createdExercise.Exercise?.Description,
                            StudyTime = createdExercise.StudyTime,
                            Bpm = createdExercise.Bpm,
                            Notes = createdExercise.Notes,
                        };

                        return Results.Created(
                            $"/api/v1/journal/{journalId}/exercise/{journalExercise.Id}",
                            exerciseResponse
                        );
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        return Results.StatusCode(500);
                    }
                });
            }
        );

        // EDIT JOURNAL EXERCISE BY ID
        group.MapPut(
            "/{journalId}/exercise/{journalExerciseId}",
            async (
                long journalId,
                long journalExerciseId,
                JournalExerciseDto dto,
                ClaimsPrincipal user,
                CoreDbContext db
            ) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty)
                    return Results.Unauthorized();

                var strategy = db.Database.CreateExecutionStrategy();

                return await strategy.ExecuteAsync(async () =>
                {
                    await using var transaction = await db.Database.BeginTransactionAsync();

                    try
                    {
                        var journalExercise = await db
                            .JournalExercises.Include(je => je.Journal)
                                .ThenInclude(j => j.Plan)
                            .Include(je => je.Exercise)
                            .FirstOrDefaultAsync(je =>
                                je.Id == journalExerciseId
                                && je.JournalId == journalId
                                && je.Journal.Plan.UserId == userId
                            );

                        if (journalExercise == null)
                            return Results.NotFound("Journal exercise not found");

                        // Validate: custom exercise requires a name
                        if (dto.ExerciseId == null && string.IsNullOrWhiteSpace(dto.Name))
                            return Results.BadRequest(
                                "Name is required when no exercise_id is provided"
                            );

                        // Adjust journal total time by the difference
                        var timeDifference = dto.StudyTime - journalExercise.StudyTime;
                        journalExercise.Journal.TotalTime += timeDifference;

                        // Update fields
                        journalExercise.ExerciseId = dto.ExerciseId;
                        journalExercise.Name = dto.Name;
                        journalExercise.Description = dto.Description;
                        journalExercise.StudyTime = dto.StudyTime;
                        journalExercise.Bpm = dto.Bpm;
                        journalExercise.Notes = dto.Notes;

                        await db.SaveChangesAsync();
                        await transaction.CommitAsync();

                        var exerciseResponse = new JournalExerciseDto
                        {
                            Id = journalExercise.Id,
                            ExerciseId = journalExercise.ExerciseId,
                            Name = journalExercise.Name ?? journalExercise.Exercise?.Name,
                            Description =
                                journalExercise.Description
                                ?? journalExercise.Exercise?.Description,
                            StudyTime = journalExercise.StudyTime,
                            Bpm = journalExercise.Bpm,
                            Notes = journalExercise.Notes,
                        };

                        return Results.Ok(exerciseResponse);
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
        group.MapDelete(
            "/{journalId}/exercise/{journalExerciseId}",
            async (long journalExerciseId, ClaimsPrincipal user, CoreDbContext db) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty)
                    return Results.Unauthorized();

                try
                {
                    var journalExercise = await db
                        .JournalExercises.Include(je => je.Journal)
                            .ThenInclude(j => j.Plan)
                        .FirstOrDefaultAsync(je =>
                            je.Id == journalExerciseId && je.Journal.Plan.UserId == userId
                        );

                    if (journalExercise == null)
                        return Results.NotFound("Journal exercise not found");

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

        // GET JOURNAL BY ID WITH JOURNAL EXERCISES
        group.MapGet(
            "/{journalId}",
            async (long journalId, ClaimsPrincipal user, CoreDbContext db) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty)
                    return Results.Unauthorized();

                try
                {
                    var journal = await db
                        .Journals.Include(j => j.Plan)
                            .ThenInclude(p => p.Instrument)
                        .Include(j => j.JournalExercises)
                            .ThenInclude(je => je.Exercise)
                        .FirstOrDefaultAsync(j => j.Id == journalId && j.Plan.UserId == userId);

                    if (journal == null)
                        return Results.NotFound("Journal not found");

                    var instrument = new InstrumentResponseDto
                    {
                        Id = journal.Plan.Instrument.Id,
                        Name = journal.Plan.Instrument.Name,
                    };

                    var journalExercises = journal
                        .JournalExercises.Select(je => new JournalExerciseDto
                        {
                            Id = je.Id,
                            ExerciseId = je.ExerciseId,
                            Name = je.Name ?? je.Exercise?.Name,
                            Description = je.Description ?? je.Exercise?.Description,
                            StudyTime = je.StudyTime,
                            Bpm = je.Bpm,
                            Notes = je.Notes,
                        })
                        .ToList();

                    var response = new JournalResponseDto
                    {
                        Id = journal.Id,
                        JournalType = journal.Type,
                        TotalTime = journal.TotalTime,
                        CreatedAt = journal.CreatedAt,
                        InstrumentName = instrument.Name,
                        PlanId = journal.PlanId,
                        JournalExercises = journalExercises,
                    };

                    return Results.Ok(response);
                }
                catch (Exception)
                {
                    return Results.StatusCode(500);
                }
            }
        );

        // GET ALL JOURNALS FOR USER
        group.MapGet(
            "/",
            async (ClaimsPrincipal user, CoreDbContext db) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty)
                    return Results.Unauthorized();

                try
                {
                    // Using .Select() directly allows EF Core to optimize the SQL query.
                    // It automatically handles the JOINs, so you don't even need .Include() here!
                    var journals = await db
                        .Journals.Where(j => j.Plan.UserId == userId) // Filter by the logged-in user
                        .Select(journal => new JournalResponseDto
                        {
                            Id = journal.Id,
                            JournalType = journal.Type,
                            TotalTime = journal.TotalTime,
                            CreatedAt = journal.CreatedAt,
                            InstrumentName = journal.Plan.Instrument.Name,
                            PlanId = journal.PlanId,
                            JournalExercises = journal
                                .JournalExercises.Select(je => new JournalExerciseDto
                                {
                                    Id = je.Id,
                                    ExerciseId = je.ExerciseId,
                                    Name = je.Name ?? je.Exercise!.Name,
                                    Description = je.Description ?? je.Exercise!.Description,
                                    StudyTime = je.StudyTime,
                                    Bpm = je.Bpm,
                                    Notes = je.Notes,
                                })
                                .ToList(),
                        })
                        .ToListAsync(); // Execute the query and return the list

                    return Results.Ok(journals);
                }
                catch (Exception)
                {
                    return Results.StatusCode(500);
                }
            }
        );
    }
}
