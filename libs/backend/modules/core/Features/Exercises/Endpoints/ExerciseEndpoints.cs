using System.Security.Claims;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Backend.Modules.Core.Features.Exercises.Endpoints;

public static class ExerciseEndpoints
{
    public static void MapExerciseEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/exercise");

        group.MapGet("/me", (ClaimsPrincipal user) =>
            {
                var userId = user.GetUserId();

                return Results.Ok(new { userId });
            }
        ).RequireAuthorization();
    }
}