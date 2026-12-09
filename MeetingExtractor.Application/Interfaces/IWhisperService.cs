namespace MeetingExtractor.Application.Interfaces;

public interface IWhisperService
{
    Task<string> TranscribeAsync(Stream audio, string fileName);
}
