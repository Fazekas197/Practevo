using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Backend.Modules.Core.Infrastructure.Data;
using Backend.Modules.Core.Features.Journals.Entities;
using Npgsql;

namespace Backend.Modules.Core;

public static class CoreModuleExtensions
{
    public static IServiceCollection AddCoreModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.MapEnum<JournalType>("Journal Type", new NpgsqlNullNameTranslator());
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<CoreDbContext>(options =>
            options.UseNpgsql(dataSource));

        return services;
    }
}