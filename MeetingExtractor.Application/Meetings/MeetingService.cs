using MeetingExtractor.Application.common;
using MeetingExtractor.Application.DTOs;
using MeetingExtractor.Application.Interfaces;
using MeetingExtractor.Domain.Entities;
using MeetingExtractor.Domain.Enums;
using MeetingExtractor.Domain.Interfaces;

namespace MeetingExtractor.Application.Meetings;

public interface IMeetingService
{
    Task<List<MeetingSummaryDto>> GetAllAsync();
    Task<MeetingDetailDto?> GetByIdAsync(Guid id);
    Task<MeetingDetailDto> CreateAsync(string title);

    Task<MeetingDetailDto?> AttachAudioAsync(
        Guid meetingId,
        Stream content,
        string fileName,
        long length,
        CancellationToken cancellationToken = default);
}

public class MeetingService : IMeetingService
{
    private readonly IMeetingRepository _repository;
    private readonly IAudioStorage _audioStorage;
    private readonly IMeetingProcessingQueue _processingQueue;

    public const int TitleMinLength = 3;
    public const int TitleMaxLength = 200;
    public const long MaxAudioSizeBytes = 100L * 1024 * 1024;

    public MeetingService(
        IMeetingRepository repository,
        IAudioStorage audioStorage,
        IMeetingProcessingQueue processingQueue)
    {
        _repository = repository;
        _audioStorage = audioStorage;
        _processingQueue = processingQueue;
    }

    private static readonly HashSet<string> AllowedAudioExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp3", ".wav", ".m4a", ".ogg", ".webm", ".flac"
    };

    public async Task<MeetingDetailDto?> AttachAudioAsync(
        Guid meetingId,
        Stream content,
        string fileName,
        long length,
        CancellationToken cancellationToken = default)
    {
        var meeting = await _repository.GetByIdAsync(meetingId);
        if (meeting is null)
        {
            return null;
        }

        if (length <= 0 || length > MaxAudioSizeBytes)
        {
            throw new AppValidationException(
                $"Audio file must be between 1 byte and {MaxAudioSizeBytes / (1024 * 1024)} MB.");
        }
        if (meeting.Status is not (MeetingStatus.Pending or MeetingStatus.Failed))
        {
            throw new AppValidationException(
                $"Audio can only be uploaded while the meeting is Pending or Failed. Current status is {meeting.Status}.");
        }

        var extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
        if (!AllowedAudioExtensions.Contains(extension))
        {
            throw new AppValidationException(
                $"Unsupported audio format '{extension}'. Allowed formats are {string.Join(", ", AllowedAudioExtensions)}.");
        }

        meeting.AudioStorageKey = await _audioStorage.SaveAsync(content, extension, cancellationToken);
        await _repository.SaveChangesAsync();

        _processingQueue.Enqueue(meeting.Id);

        return meeting.ToDetailDto();
    }

    public async Task<MeetingDetailDto> CreateAsync(string title)
    {
        var normalizedTitle = title?.Trim() ?? string.Empty;

        if (normalizedTitle.Length < TitleMinLength || normalizedTitle.Length > TitleMaxLength)
        {
            throw new AppValidationException(
                $"Title must be between {TitleMinLength} and {TitleMaxLength} characters.");
        }

        var meeting = new Meeting
        {
            Id = Guid.NewGuid(),
            Title = normalizedTitle,
            Status = MeetingStatus.Pending
        };

        _repository.Add(meeting);
        await _repository.SaveChangesAsync();

        return meeting.ToDetailDto();
    }

    public async Task<List<MeetingSummaryDto>> GetAllAsync()
    {
        var meetings = await _repository.GetAllAsync();
        return meetings.Select(meeting => meeting.ToSummaryDto()).ToList();
    }

    public async Task<MeetingDetailDto?> GetByIdAsync(Guid id)
    {
        var meeting = await _repository.GetByIdAsync(id);
        return meeting?.ToDetailDto();
    }
}