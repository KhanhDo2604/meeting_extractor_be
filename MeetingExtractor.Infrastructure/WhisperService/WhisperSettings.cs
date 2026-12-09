using System;

namespace MeetingExtractor.Infrastructure.WhisperService;

public class WhisperSettings
{
    public const string SectionName = "Whisper";

    public string BaseUrl { get; set; } = "http://localhost:8000/";
    public int TimeoutMinutes { get; set; } = 10;
}
