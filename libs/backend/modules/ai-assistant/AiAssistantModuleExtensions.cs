using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using System.ClientModel;

namespace Backend.Modules.AiAssistant;

public static class AiAssistantModuleExtensions
{
    public static IServiceCollection AddAiAssistantModule(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<OpenAIClient>(_ =>
        {
            var apiKey = configuration["OpenRouter:ApiKey"]
                         ?? throw new InvalidOperationException("OpenRouter API key is missing in configuration.");

            var options = new OpenAIClientOptions
            {
                Endpoint = new Uri("https://openrouter.ai/api/v1")
            };

            return new OpenAIClient(new ApiKeyCredential(apiKey), options);
        });

        return services;
    }
}
