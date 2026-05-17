using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Backend.Modules.AiAssistant.Infrastructure;

public class OpenRouterService(HttpClient httpClient)
{
    public async Task<string?> ChatAsync(OpenRouterRequest request, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "https://openrouter.ai/api/v1/chat/completions", request, ct);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"OpenRouter returned {response.StatusCode}: {errorBody}");
        }

        var doc = await response.Content.ReadFromJsonAsync<JsonDocument>(ct);

        return doc?.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();
    }
}

public class OpenRouterRequest
{
    [JsonPropertyName("model")] public string Model { get; set; } = string.Empty;

    [JsonPropertyName("messages")] public List<OpenRouterMessage> Messages { get; set; } = [];

    [JsonPropertyName("stream")] public bool Stream { get; set; } = false;

    [JsonPropertyName("provider")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OpenRouterProvider? Provider { get; set; }

    [JsonPropertyName("reasoning")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OpenRouterReasoning? Reasoning { get; set; }

    // Escape hatch for OpenRouter fields not yet modeled as typed properties.
    // Keys serialize directly into the request body. Use sparingly — prefer typed properties.
    [JsonExtensionData] public Dictionary<string, JsonElement>? ExtraFields { get; init; }
}

public class OpenRouterMessage
{
    [JsonPropertyName("role")] public string Role { get; set; } = string.Empty;

    [JsonPropertyName("content")] public string Content { get; set; } = string.Empty;
}

public class OpenRouterProvider
{
    [JsonPropertyName("order")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Order { get; set; }

    [JsonPropertyName("allow_fallbacks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllowFallbacks { get; set; }

    [JsonPropertyName("data_collection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DataCollection { get; set; }
}

public class OpenRouterReasoning
{
    [JsonPropertyName("effort")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Effort { get; set; }

    [JsonPropertyName("max_tokens")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxTokens { get; set; }

    [JsonPropertyName("exclude")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Exclude { get; set; }
}
