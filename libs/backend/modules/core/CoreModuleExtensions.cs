using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Backend.Modules.Core.Infrastructure.Data;

namespace Backend.Modules.Core;

public static class CoreModuleExtensions
{
    public static IServiceCollection AddCoreModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<CoreDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                // This is the new .NET 10 requirement! 
                // It maps the enum at both the driver AND Entity Framework levels simultaneously.
                npgsqlOptions.MapEnum<JournalType>("Journal Type");
            }));

        return services;
    }
}