using QuestLog.Domain.Entities;

namespace QuestLog.Application.Interfaces;

public interface IQuestRepository
{
    Task<Quest?> GetByIdAsync(Guid id);
    Task<List<Quest>> GetByUserIdAsync(Guid userId, string? status = null, string? tag = null);
    Task<Quest> CreateAsync(Quest quest);
    Task UpdateAsync(Quest quest);
    Task DeleteAsync(Guid id);
    Task<int> GetCompletedCountForDateAsync(Guid userId, DateTime date);
    Task<List<Quest>> GetCompletedQuestsInRangeAsync(Guid userId, DateTime from, DateTime to);
}
