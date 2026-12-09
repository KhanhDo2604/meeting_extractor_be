using System.Net.Http.Headers;
using MeetingExtractor.Application.Interfaces;
using MeetingExtractor.Application.Meetings;
using MeetingExtractor.Domain.Interfaces;
using MeetingExtractor.Infrastructure.AiProviders;
using MeetingExtractor.Infrastructure.Events;
using MeetingExtractor.Infrastructure.Persistence;
using MeetingExtractor.Infrastructure.Persistence.Repositories;
using MeetingExtractor.Infrastructure.Storage;
using MeetingExtractor.Infrastructure.WhisperService;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeetingExtractor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. Set it with dotnet user-secrets.");
        }

        var aiSettings = configuration.GetSection(AiSettings.SectionName).Get<AiSettings>() ?? new AiSettings();
        var whisperSettings = configuration.GetSection(WhisperSettings.SectionName).Get<WhisperSettings>() ?? new WhisperSettings();

        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
        services.Configure<AiSettings>(configuration.GetSection(AiSettings.SectionName));
        services.AddHttpClient();

        switch (aiSettings.Provider)
        {
            case var provider when string.Equals(provider, "Groq", StringComparison.OrdinalIgnoreCase):
                if (string.IsNullOrWhiteSpace(aiSettings.GroqApiKey))
                {
                    throw new InvalidOperationException(
                        "AiSettings:GroqApiKey is not configured. Set it with dotnet user-secrets.");
                }

                services.AddHttpClient(AiHttpClientNames.Groq, client =>
                {
                    client.BaseAddress = new Uri("https://api.groq.com/openai/");
                    client.Timeout = TimeSpan.FromSeconds(60);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aiSettings.GroqApiKey);
                });

                services.AddSingleton(new ChatCompletionsOptions(
                    AiHttpClientNames.Groq,
                    aiSettings.GroqModel,
                    false
                ));
                break;

            case var provider when string.Equals(provider, "Ollama", StringComparison.OrdinalIgnoreCase):
                services.AddHttpClient(AiHttpClientNames.Groq, client =>
                {
                    client.BaseAddress = new Uri(aiSettings.OllamaBaseUrl);
                    client.Timeout = TimeSpan.FromMinutes(5);
                });
                services.AddSingleton(new ChatCompletionsOptions(
                    AiHttpClientNames.Ollama,
                    aiSettings.OllamaModel,
                    true
                ));
                break;

            default:
                throw new InvalidOperationException($"Unsupported AI provider '{aiSettings.Provider}'.");
        }


        services.AddHttpClient(WhisperHttpService.HttpClientName, client =>
        {
            client.BaseAddress = new Uri(whisperSettings.BaseUrl);
            client.Timeout = TimeSpan.FromMinutes(whisperSettings.TimeoutMinutes);
        });
        services.AddScoped<IWhisperService, WhisperHttpService>();

        services.Configure<AudioStorageSettings>(configuration.GetSection(AudioStorageSettings.SectionName));
        services.AddSingleton<IAudioStorage, LocalAudioStorage>();

        services.AddScoped<IMeetingRepository, MeetingRepository>();

        services.AddScoped<IMeetingEventPublisher, MeetingEventPublisher>();
        return services;
    }
}
