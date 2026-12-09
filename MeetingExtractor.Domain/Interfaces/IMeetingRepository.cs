using MeetingExtractor.Domain.Entities;

namespace MeetingExtractor.Domain.Interfaces
{
    public interface IMeetingRepository
    {
        Task<List<Meeting>> GetAllAsync();
        Task<Meeting?> GetByIdAsync(Guid id);
        void Add(Meeting meeting);
        Task SaveChangesAsync();
    }
}
