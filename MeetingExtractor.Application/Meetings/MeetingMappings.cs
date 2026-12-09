using System;
using MeetingExtractor.Application.DTOs;
using MeetingExtractor.Domain.Entities;

namespace MeetingExtractor.Application.Meetings;

public static class MeetingMappings
{
    public static MeetingSummaryDto ToSummaryDto(this Meeting meeting) => new(meeting.Id, meeting.Title, meeting.Status, meeting.CreatedAt);

    public static ActionItemDto ToDto(this ActionItem item) =>
        new(item.Id, item.Task, item.Owner, item.Deadline, item.IsDone);

    public static MeetingDetailDto ToDetailDto(this Meeting meeting) =>
        new(
            meeting.Id,
            meeting.Title,
            meeting.Status,
            meeting.CreatedAt,
            HasAudio: meeting.AudioStorageKey is not null,
            meeting.Transcript,
            meeting.Summary,
            meeting.ActionItems.Select(item => item.ToDto()).ToList());
}
