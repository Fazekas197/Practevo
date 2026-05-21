using Backend.Modules.AiAssistant.Features.Assistant.Services;
using Backend.Modules.AiAssistant.Infrastructure;
using Backend.Modules.AiAssistant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.NameTranslation;

namespace Backend.Modules.AiAssistant;

public static class AiAssistantModuleExtensions
{
    private static readonly NpgsqlNullNameTranslator NullNameTranslator = new();

    public static IServiceCollection AddAiAssistantModule(this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AiAssistantDbContext>(options =>
            options.UseNpgsql(connectionString,
                npgsqlOptions =>
                {
                    npgsqlOptions.MapEnum<AgentType>("agent_type", nameTranslator: NullNameTranslator);
                }));

        var apiKey = configuration["OpenRouter:ApiKey"]
                     ?? throw new InvalidOperationException("OpenRouter API key is missing in configuration.");

        services.AddHttpClient<OpenRouterService>(client =>
        {
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            client.DefaultRequestHeaders.Add("HTTP-Referer", "https://practevo.com");
            client.DefaultRequestHeaders.Add("X-Title", "Practevo");
        });

        services.Configure<QuotaOptions>(configuration.GetSection(QuotaOptions.SectionName));
        services.AddScoped<QuotaService>();
        services.AddSingleton<AgentRegistry>();

        return services;
    }
}