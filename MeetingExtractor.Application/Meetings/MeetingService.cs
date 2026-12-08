using MeetingExtractor.Application.common;
using MeetingExtractor.Application.DTOs;
using MeetingExtractor.Domain.Entities;
using MeetingExtractor.Domain.Enums;
using MeetingExtractor.Domain.Interfaces;

namespace MeetingExtractor.Application.Meetings;

public interface IMeetingService
{
    Task<List<MeetingSummaryDto>> GetAllAsync();
    Task<MeetingDetailDto?> GetByIdAsync(Guid id);
    Task<MeetingDetailDto> CreateAsync(string title);
}

public class MeetingService : IMeetingService
{
    private readonly IMeetingRepository _repository;

    public const int TitleMinLength = 3;
    public const int TitleMaxLength = 200;

    public MeetingService(IMeetingRepository repository)
    {
        _repository = repository;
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