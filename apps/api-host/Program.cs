using Backend.Modules.Core;
using Backend.Modules.Identity;
using Backend.Modules.Identity.Features.Profiles.Endpoints;
using Backend.Modules.Core.Features.Exercises.Endpoints;
using Backend.Modules.Core.Features.Plans.Endpoints;
using Backend.Modules.Core.Features.Journals.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var frontendUrl = builder.Configuration["FRONTEND_URL"] ?? "http://localhost:3000";

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(frontendUrl)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddCoreModule(builder.Configuration);
builder.Services.AddIdentityModule(builder.Configuration);

var app = builder.Build();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

var apiV1 = app.MapGroup("/api/v1");

apiV1.MapIdentityEndpoints();
apiV1.MapExerciseEndpoints();
apiV1.MapPlanEndpoints();
apiV1.MapJournalEndpoints();

app.Run();