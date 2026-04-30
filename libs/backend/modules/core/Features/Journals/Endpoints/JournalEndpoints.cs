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
    }
}
