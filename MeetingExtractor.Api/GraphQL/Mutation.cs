using MeetingExtractor.Application.DTOs;
using MeetingExtractor.Application.Meetings;

namespace MeetingExtractor.Api.GraphQL;

public class Mutation
{
    public Task<MeetingDetailDto> CreateMeeting([Service] IMeetingService meetingService, string title)
    => meetingService.CreateAsync(title);
}
