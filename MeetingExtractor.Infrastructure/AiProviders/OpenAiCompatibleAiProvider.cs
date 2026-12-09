using System;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MeetingExtractor.Application.Interfaces;

namespace MeetingExtractor.Infrastructure.AiProviders;

public class OpenAiCompatibleAiProvider : IAiProvider
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ChatCompletionsOptions _options;

    public OpenAiCompatibleAiProvider(IHttpClientFactory httpClientFactory, ChatCompletionsOptions options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options;
    }

    public async Task<string> GenerateReplyAsync(string prompt)
    {
        var client = _httpClientFactory.CreateClient(_options.HttpClientName);

        var request = new ChatRequest(
            _options.Model,
            [new ChatMessage("user", prompt)],
            _options.UseJsonMode ? new ResponseFormat("json_object") : null);

        using var response = await client.PostAsJsonAsync("v1/chat/completions", request);
        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(responseStream);

        return document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }

    private sealed record ChatRequest(
        string Model,
        IReadOnlyList<ChatMessage> Messages,
        [property: JsonPropertyName("response_format")]
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        ResponseFormat? ResponseFormat);

    private sealed record ChatMessage(string Role, string Content);

    private sealed record ResponseFormat(string Type);
}
