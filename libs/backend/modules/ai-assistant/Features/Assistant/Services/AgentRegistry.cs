using System.Collections.Frozen;
using System.Reflection;
using System.Text.Json;
using Backend.Modules.AiAssistant.Infrastructure;

namespace Backend.Modules.AiAssistant.Features.Assistant.Services;

public sealed record Agent(
    string ModelId,
    string SystemPrompt,
    float Temperature,
    int MaxTokens)
{
    public OpenRouterRequest ToRequest(string userMessage, string? systemPromptOverride = null) => new()
    {
        Model = ModelId,
        Messages =
        [
            new OpenRouterMessage { Role = "system", Content = systemPromptOverride ?? SystemPrompt },
            new OpenRouterMessage { Role = "user", Content = userMessage }
        ],
        ExtraFields = new Dictionary<string, JsonElement>
        {
            ["temperature"] = JsonSerializer.SerializeToElement(Temperature),
            ["max_tokens"] = JsonSerializer.SerializeToElement(MaxTokens)
        }
    };
}

public enum AgentType
{
    Teacher,
    ExerciseGenerator
}

public static class AgentRegistry
{
    public static FrozenDictionary<AgentType, Agent> Agents { get; }

    public static readonly Agent Router = new(
        ModelId: "meta-llama/llama-3-8b-instruct",
        SystemPrompt: LoadPrompt("Router"),
        Temperature: 0.1f,
        MaxTokens: 10);

    static AgentRegistry()
    {
        var agents = new Dictionary<AgentType, Agent>
        {
            [AgentType.Teacher] = new(
                ModelId: "meta-llama/llama-3-8b-instruct",
                SystemPrompt: LoadPrompt(AgentType.Teacher),
                Temperature: 0.8f,
                MaxTokens: 1000),

            [AgentType.ExerciseGenerator] = new(
                ModelId: "meta-llama/llama-3-8b-instruct",
                SystemPrompt: LoadPrompt(AgentType.ExerciseGenerator),
                Temperature: 0.3f,
                MaxTokens: 1200)
        };

        // Validate every enum value has an entry
        foreach (var agentType in Enum.GetValues<AgentType>())
        {
            if (!agents.ContainsKey(agentType))
            {
                throw new InvalidOperationException(
                    $"AgentRegistry is missing configuration for AgentType.{agentType}.");
            }
        }

        Agents = agents.ToFrozenDictionary();
    }

    private static string LoadPrompt(AgentType agentType) => LoadPrompt(agentType.ToString());

    private static string LoadPrompt(string name)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"Backend.Modules.AiAssistant.Features.Assistant.Prompts.{name}.md";

        using var stream = assembly.GetManifestResourceStream(resourceName)
                           ?? throw new InvalidOperationException(
                               $"Embedded resource '{resourceName}' not found. " +
                               $"Ensure the file Features/Assistant/Prompts/{name}.md exists and is marked as EmbeddedResource.");

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
