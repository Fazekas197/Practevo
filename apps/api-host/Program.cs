using Backend.Modules.Core;
using Backend.Modules.Identity;
using Backend.Modules.AiAssistant;
using Backend.Modules.Analytics;
using Backend.Modules.Identity.Features.Profiles.Endpoints;
using Backend.Modules.Core.Features.Exercises.Endpoints;
using Backend.Modules.Core.Features.Plans.Endpoints;
using Backend.Modules.Core.Features.Journals.Endpoints;
using Backend.Modules.AiAssistant.Features.Assistant.Endpoints;
using Backend.Modules.Analytics.Features.PlanAnalytics.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddCoreModule(builder.Configuration);
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddAiAssistantModule(builder.Configuration);
builder.Services.AddAnalyticsModule(builder.Configuration);

// MediatR — scan all module assemblies for handlers
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(CoreModuleExtensions).Assembly,
    typeof(AnalyticsModuleExtensions).Assembly
));

var app = builder.Build();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

var apiV1 = app.MapGroup("/api/v1");

apiV1.MapIdentityEndpoints();
apiV1.MapExerciseEndpoints();
apiV1.MapPlanEndpoints();
apiV1.MapJournalEndpoints();
apiV1.MapAssistantEndpoints();
apiV1.MapAnalyticsEndpoints();

app.Run();