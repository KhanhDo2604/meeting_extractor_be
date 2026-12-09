using System;

namespace MeetingExtractor.Infrastructure.Storage;

public class AudioStorageSettings
{
    public const string SectionName = "AudioStorage";
    public string RootPath { get; set; } = "UploadedAudios";
}
