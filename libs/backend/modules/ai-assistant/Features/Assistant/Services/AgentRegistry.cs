using System.Collections.Frozen;
using System.Reflection;

namespace Backend.Modules.AiAssistant.Features.Assistant.Services;

public sealed record Agent(
    string ModelId,
    string SystemPrompt,
    float Temperature,
    int MaxTokens);

public enum AgentType
{
    Teacher,
    ExerciseGenerator
}

public static class AgentRegistry
{
    public static FrozenDictionary<AgentType, Agent> Agents { get; }

    static AgentRegistry()
    {
        var agents = new Dictionary<AgentType, Agent>
        {
            [AgentType.Teacher] = new(
                ModelId: "google/gemini-2.5-flash-preview",
                SystemPrompt: LoadPrompt(AgentType.Teacher),
                Temperature: 0.8f,
                MaxTokens: 1000),

            [AgentType.ExerciseGenerator] = new(
                ModelId: "deepseek/deepseek-r1-zero:free",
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

    private static string LoadPrompt(AgentType agentType)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"Backend.Modules.AiAssistant.Features.Assistant.Prompts.{agentType}.md";

        using var stream = assembly.GetManifestResourceStream(resourceName)
                           ?? throw new InvalidOperationException(
                               $"Embedded resource '{resourceName}' not found. " +
                               $"Ensure the file Features/Assistant/Prompts/{agentType}.md exists and is marked as EmbeddedResource.");

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
