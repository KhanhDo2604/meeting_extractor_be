using System;

namespace MeetingExtractor.Application.Interfaces;

public interface IAudioStorage
{
    Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default);
    Stream OpenRead(string storageKey);
}
