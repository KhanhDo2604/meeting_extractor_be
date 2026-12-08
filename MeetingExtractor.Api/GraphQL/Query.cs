using MeetingExtractor.Application.DTOs;
using MeetingExtractor.Application.Meetings;
using MeetingExtractor.Domain.Entities;
using MeetingExtractor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MeetingExtractor.Api.GraphQL;

public class Query
{
    public Task<List<MeetingSummaryDto>> GetMeetings([Service] IMeetingService meetingService)
    {
        return meetingService.GetAllAsync();
    }

    public Task<MeetingDetailDto?> GetMeetingById([Service] IMeetingService meetingService, Guid id)
    {
        return meetingService.GetByIdAsync(id);
    }
}
