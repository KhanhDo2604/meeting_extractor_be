using MeetingExtractor.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace MeetingExtractor.Infrastructure.Storage;

public class LocalAudioStorage : IAudioStorage
{
    private const int BufferSize = 81920;

    private readonly string _rootPath;

    public LocalAudioStorage(IOptions<AudioStorageSettings> settings)
    {
        _rootPath = Path.GetFullPath(settings.Value.RootPath);
    }

    private string ResolvePath(string storageKey)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, storageKey));

        if (!fullPath.StartsWith(_rootPath, StringComparison.Ordinal) || fullPath.Length == _rootPath.Length)
        {
            throw new InvalidOperationException(
                $"Storage key '{storageKey}' does not resolve to a file inside the audio storage root.");
        }

        return fullPath;
    }

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_rootPath);

        var storageKey = $"{Guid.NewGuid():N}{extension}";

        await using var file = new FileStream(
            ResolvePath(storageKey),
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            BufferSize,
            useAsync: true);

        await content.CopyToAsync(file, cancellationToken);

        return storageKey;
    }

    public Stream OpenRead(string storageKey)
    {
        return File.OpenRead(ResolvePath(storageKey));
    }
}