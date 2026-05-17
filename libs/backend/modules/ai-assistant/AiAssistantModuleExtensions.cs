using Backend.Modules.AiAssistant.Features.Assistant.Services;
using Backend.Modules.AiAssistant.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Modules.AiAssistant;

public static class AiAssistantModuleExtensions
{
    public static IServiceCollection AddAiAssistantModule(this IServiceCollection services,
        IConfiguration configuration)
    {
        var apiKey = configuration["OpenRouter:ApiKey"]
                     ?? throw new InvalidOperationException("OpenRouter API key is missing in configuration.");

        services.AddHttpClient<OpenRouterService>(client =>
        {
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            client.DefaultRequestHeaders.Add("HTTP-Referer", "https://practevo.com");
            client.DefaultRequestHeaders.Add("X-Title", "Practevo");
        });

        // Eagerly initialize AgentRegistry so missing prompts or config errors surface at startup
        _ = AgentRegistry.Agents;

        return services;
    }
}
