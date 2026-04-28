using Backend.Modules.Core;
using Backend.Modules.Identity;
using Backend.Modules.Identity.Features.Profiles.Endpoints;
using Backend.Modules.Core.Features.Exercises.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCoreModule(builder.Configuration);
builder.Services.AddIdentityModule(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication(); 

app.UseAuthorization();  

var apiV1 = app.MapGroup("/api/v1");

apiV1.MapIdentityEndpoints();
apiV1.MapExerciseEndpoints();

app.Run();