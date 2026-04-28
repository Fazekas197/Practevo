using System.Security.Claims;
using Backend.Shared.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Backend.Modules.Identity.Features.Profiles.Endpoints;

public static class IdentityEndpoints
{
    public static void MapIdentityEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/identity");

        group
            .MapGet(
                "/me",
                (ClaimsPrincipal user) =>
                {
                    // This will now work because of the using statement above
                    var userId = user.GetUserId();

                    if (userId == Guid.Empty)
                    {
                        return Results.Unauthorized();
                    }

                    return Results.Ok(new { Message = "Success!", UserId = userId });
                }
            )
            .RequireAuthorization();
    }
}
