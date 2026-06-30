using System.Collections.Frozen;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Backend.Modules.AiAssistant.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace Backend.Modules.AiAssistant.Features.Assistant.Services;

public sealed record Agent(
    string ModelId,
    string SystemPrompt,
    float? Temperature = null,
    int? MaxTokens = null,
    OpenRouterReasoning? Reasoning = null)
{
    public OpenRouterRequest ToRequest(string userMessage, string? systemPromptOverride = null,
        IEnumerable<OpenRouterMessage>? history = null)
    {
        var extraFields = new Dictionary<string, JsonElement>();

        AddIfNotNull("temperature", Temperature);
        AddIfNotNull("max_tokens", MaxTokens);

        var messages = new List<OpenRouterMessage>
        {
            new() { Role = "system", Content = systemPromptOverride ?? SystemPrompt }
        };

        if (history != null)
        {
            messages.AddRange(history);
        }

        messages.Add(new() { Role = "user", Content = userMessage });

        return new OpenRouterRequest
        {
            Model = ModelId,
            Messages = messages,
            Reasoning = Reasoning,
            ExtraFields = extraFields.Count > 0 ? extraFields : null
        };

        void AddIfNotNull<T>(string key, T? value) where T : struct
        {
            if (value.HasValue) extraFields[key] = JsonSerializer.SerializeToElement(value.Value);
        }
    }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AgentType
{
    Teacher,
    ExerciseGenerator
}

public class AgentRegistry
{
    public FrozenDictionary<AgentType, Agent> Agents { get; }
    public Agent Router { get; }

    public AgentRegistry(IConfiguration configuration)
    {
        var models = configuration.GetSection("AiAssistant:Models");

        Router = new(
            ModelId: models["Router"] ?? "google/gemma-3-27b-it",
            SystemPrompt: LoadPrompt("Router"),
            Temperature: 0.1f,
            MaxTokens: 30,
            Reasoning: new OpenRouterReasoning { Exclude = true });

        var agents = new Dictionary<AgentType, Agent>
        {
            [AgentType.Teacher] = new(
                ModelId: models[nameof(AgentType.Teacher)] ?? "meta-llama/llama-3-8b-instruct",
                SystemPrompt: LoadPrompt(AgentType.Teacher),
                Temperature: 0.65f,
                MaxTokens: 2000),

            [AgentType.ExerciseGenerator] = new(
                ModelId: models[nameof(AgentType.ExerciseGenerator)] ?? "meta-llama/llama-3-8b-instruct",
                SystemPrompt: LoadPrompt(AgentType.ExerciseGenerator),
                Temperature: 0.3f,
                MaxTokens: 1500)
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
