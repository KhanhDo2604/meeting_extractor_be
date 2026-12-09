namespace MeetingExtractor.Application.Interfaces;

public interface IMeetingProcessingQueue
{
    void Enqueue(Guid meetingId);
}