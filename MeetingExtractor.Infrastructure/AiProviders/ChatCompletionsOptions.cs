namespace MeetingExtractor.Infrastructure.AiProviders;

public sealed record ChatCompletionsOptions(string HttpClientName, string Model, bool UseJsonMode);
