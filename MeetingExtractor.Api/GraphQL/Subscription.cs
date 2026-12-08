using MeetingExtractor.Application.DTOs;
using MeetingExtractor.Application.Meetings;
using MeetingExtractor.Domain.Entities;

namespace MeetingExtractor.Api.GraphQL;

public class Subscription
{
    [Subscribe]
    [Topic("MeetingStatusChanged_{meetingId}")]
    public MeetingSummaryDto OnMeetingStatusChange(
        Guid meetingId,
        [EventMessage] Meeting meeting)
    {
        return meeting.ToSummaryDto();
    }
}
