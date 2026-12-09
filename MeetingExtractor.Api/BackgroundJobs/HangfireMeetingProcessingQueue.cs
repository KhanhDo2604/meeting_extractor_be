using Hangfire;
using MeetingExtractor.Application.Interfaces;
using MeetingExtractor.Application.Meetings;

namespace MeetingExtractor.Api.BackgroundJobs;

public class HangfireMeetingProcessingQueue : IMeetingProcessingQueue
{
    private readonly IBackgroundJobClient _backgroundJobClient;

    public HangfireMeetingProcessingQueue(IBackgroundJobClient backgroundJobClient)
    {
        _backgroundJobClient = backgroundJobClient;
    }

    public void Enqueue(Guid meetingId)
    {
        _backgroundJobClient.Enqueue<IMeetingProcessingService>(
            service => service.ProcessMeetingAudioAsync(meetingId));
    }
}