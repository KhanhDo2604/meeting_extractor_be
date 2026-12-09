using MeetingExtractor.Application.Interfaces;
using System.Text.Json;

namespace MeetingExtractor.Infrastructure.WhisperService;

public class WhisperHttpService : IWhisperService
{
    public const string HttpClientName = "Whisper";

    private readonly IHttpClientFactory _httpClientFactory;

    public WhisperHttpService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<string> TranscribeAsync(Stream audio, string fileName)
    {
        var client = _httpClientFactory.CreateClient(HttpClientName);

        using var form = new MultipartFormDataContent();
        using var fileContent = new StreamContent(audio);
        form.Add(fileContent, "audio_file", fileName);

        using var response = await client.PostAsync("transcribe", form);
        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(responseStream);

        return document.RootElement.GetProperty("transcript").GetString() ?? string.Empty;
    }
}
