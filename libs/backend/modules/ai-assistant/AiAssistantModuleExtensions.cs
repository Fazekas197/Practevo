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

        return services;
    }
}
