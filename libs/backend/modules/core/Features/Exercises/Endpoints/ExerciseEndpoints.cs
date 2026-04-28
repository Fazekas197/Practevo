using System.Security.Claims;
using System.Text.Json;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Backend.Modules.Core.Features.Exercises.DTOs;
using Backend.Modules.Core.Infrastructure.Data;

namespace Backend.Modules.Core.Features.Exercises.Endpoints;

public static class ExerciseEndpoints
{
    public static void MapExerciseEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/exercise").RequireAuthorization();

        group.MapPost("/", async (CreateExerciseDto dto, ClaimsPrincipal user, CoreDbContext db) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            // 1. Create the Execution Strategy (Required when EnableRetryOnFailure is used)
            var strategy = db.Database.CreateExecutionStrategy();

            // 2. Wrap everything in the strategy
            var result = await strategy.ExecuteAsync(async () =>
            {
                // 3. Begin the Transaction
                await using var transaction = await db.Database.BeginTransactionAsync();

                try
                {
                    // --- STEP 1: Insert Exercise ---
                    var exercise = new Exercise
                    {
                        UserId = userId,
                        StudyAreaId = dto.StudyAreaId,
                        Name = dto.Name,
                        Description = dto.Description ?? "",
                        Steps = JsonSerializer.Serialize(dto.Steps),
                        AiGenerated = false,
                        CreatedAt = DateTime.UtcNow
                    };

                    db.Exercises.Add(exercise);
                    await db.SaveChangesAsync(); // Saves and gets the new ID

                    // --- STEP 2: Insert Tips ---
                    if (dto.Tips.Count != 0)
                    {
                        var tips = dto.Tips.Select((tipContent, index) => new ExerciseTip
                        {
                            ExerciseId = exercise.Id,
                            OrderNr = index + 1,
                            Content = tipContent,
                            CreatedAt = DateTime.UtcNow
                        }).ToList();

                        db.ExerciseTips.AddRange(tips);
                        await db.SaveChangesAsync();
                    }

                    // 4. Commit the Transaction if BOTH saves succeeded
                    await transaction.CommitAsync();

                    // Return the successful entity so we can send it back to the client
                    return exercise;
                }
                catch (Exception)
                {
                    // 5. Rollback if ANYTHING fails
                    await transaction.RollbackAsync();
                    throw; // Re-throw to be caught by global error handlers
                }
            });

            // 6. Return the HTTP Response
            return Results.Created($"/api/v1/exercise/{result.Id}", new
            {
                Message = "Exercise created successfully!",
                ExerciseId = result.Id
            });
        });

        group.MapGet("/", async (ClaimsPrincipal user, CoreDbContext db) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            // 1. Fetch data from DB with explicitly joined tables
            var exercises = await db.Exercises
                .Include(e => e.ExerciseTips) // Join the Tips table
                .Include(e => e.StudyArea) // Join the StudyAreas table
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            // 2. Map Entities to DTOs in-memory
            var responseDtos = exercises.Select(e => new ExerciseResponseDto
            {
                Id = e.Id,
                CreatedAt = e.CreatedAt,
                Name = e.Name,
                Description = e.Description,

                // Convert the Postgres JSON string back into a C# List of objects
                Steps = string.IsNullOrEmpty(e.Steps)
                    ? new List<ExerciseStepDto>()
                    : JsonSerializer.Deserialize<List<ExerciseStepDto>>(e.Steps, jsonOptions) ??
                      new List<ExerciseStepDto>(),

                // Map the Tips
                ExerciseTips = e.ExerciseTips
                    .OrderBy(t => t.OrderNr)
                    .Select(t => new ExerciseTipResponseDto
                    {
                        OrderNr = t.OrderNr,
                        Content = t.Content
                    }).ToList(),

                // Map the Study Area (checking for null just in case)
                StudyArea = new StudyAreaResponseDto
                {
                    Id = e.StudyArea.Id,
                    Name = e.StudyArea.Name
                }
            }).ToList();

            // 3. Return the clean list!
            return Results.Ok(responseDtos);
        });

        group.MapDelete("/{exerciseId}", async (ClaimsPrincipal user, CoreDbContext db, long exerciseId) =>
        {
            var userId = user.GetUserId();
            if (userId == Guid.Empty) return Results.Unauthorized();

            try
            {
                // Executes a direct SQL DELETE statement. 
                // No ChangeTracker, no ExecutionStrategy delegate needed.
                var rowsDeleted = await db.Exercises
                    .Where(x => x.Id == exerciseId && x.UserId == userId)
                    .ExecuteDeleteAsync();

                return rowsDeleted > 0
                    ? Results.Ok("Exercise deleted successfully")
                    : Results.NotFound("Exercise not found");
            }
            catch (Exception)
            {
                // If a catastrophic timeout happens here, just return 500. 
                // Do NOT use 'db' again in this block.
                return Results.StatusCode(500);
            }
        });

        group.MapPut("/{exerciseId}",
            async (ClaimsPrincipal user, CoreDbContext db, long exerciseId, CreateExerciseDto dto) =>
            {
                var userId = user.GetUserId();
                if (userId == Guid.Empty) return Results.Unauthorized();

                var strategy = db.Database.CreateExecutionStrategy();

                try
                {
                    await strategy.ExecuteAsync(async () =>
                    {
                        await using var transaction = await db.Database.BeginTransactionAsync();

                        try
                        {
                            var exercise = await db.Exercises
                                .Include(e => e.ExerciseTips)
                                .FirstOrDefaultAsync(x => x.Id == exerciseId && x.UserId == userId);

                            if (exercise == null)
                                throw new KeyNotFoundException("Exercise not found");

                            // Update exercise fields
                            exercise.Name = dto.Name;
                            exercise.Description = dto.Description ?? "";
                            exercise.Steps = JsonSerializer.Serialize(dto.Steps);
                            exercise.StudyAreaId = dto.StudyAreaId;

                            // Replace tips: remove old, add new
                            db.ExerciseTips.RemoveRange(exercise.ExerciseTips);

                            if (dto.Tips.Count != 0)
                            {
                                var tips = dto.Tips.Select((tipContent, index) => new ExerciseTip
                                {
                                    ExerciseId = exercise.Id,
                                    OrderNr = index + 1,
                                    Content = tipContent,
                                    CreatedAt = DateTime.UtcNow
                                }).ToList();

                                db.ExerciseTips.AddRange(tips);
                            }

                            await db.SaveChangesAsync();
                            await transaction.CommitAsync();
                        }
                        catch (KeyNotFoundException)
                        {
                            await transaction.RollbackAsync();
                            throw;
                        }
                        catch (Exception)
                        {
                            await transaction.RollbackAsync();
                            throw;
                        }
                    });

                    return Results.Ok("Exercise updated successfully");
                }
                catch (KeyNotFoundException ex)
                {
                    return Results.NotFound(ex.Message);
                }
                catch (Exception)
                {
                    return Results.StatusCode(500);
                }
            });
    }
}