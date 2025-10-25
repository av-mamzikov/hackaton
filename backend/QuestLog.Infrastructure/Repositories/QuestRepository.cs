using Microsoft.EntityFrameworkCore;
using QuestLog.Application.Interfaces;
using QuestLog.Domain.Entities;
using QuestLog.Infrastructure.Data;

namespace QuestLog.Infrastructure.Repositories;

public class QuestRepository : IQuestRepository
{
    private readonly QuestLogDbContext _context;

    public QuestRepository(QuestLogDbContext context)
    {
        _context = context;
    }

    public async Task<Quest?> GetByIdAsync(Guid id)
    {
        return await _context.Quests.FindAsync(id);
    }

    public async Task<List<Quest>> GetByUserIdAsync(Guid userId, string? status = null, string? tag = null)
    {
        var query = _context.Quests.Where(q => q.UserId == userId && !q.IsDeleted);

        if (!string.IsNullOrEmpty(status) && status != "all")
        {
            var statusEnum = Enum.Parse<QuestStatus>(status, true);
            query = query.Where(q => q.Status == statusEnum);
        }

        var quests = await query.OrderByDescending(q => q.CreatedAt).ToListAsync();

        // Filter by tag in memory since EF Core SQLite can't translate List<string>.Contains()
        if (!string.IsNullOrEmpty(tag))
        {
            quests = quests.Where(q => q.Tags.Contains(tag)).ToList();
        }

        return quests;
    }

    public async Task<Quest> CreateAsync(Quest quest)
    {
        _context.Quests.Add(quest);
        await _context.SaveChangesAsync();
        return quest;
    }

    public async Task UpdateAsync(Quest quest)
    {
        _context.Quests.Update(quest);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var quest = await GetByIdAsync(id);
        if (quest != null)
        {
            quest.IsDeleted = true;
            quest.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetCompletedCountForDateAsync(Guid userId, DateTime date)
    {
        return await _context.Quests
            .Where(q => q.UserId == userId 
                && q.Status == QuestStatus.Done 
                && q.CompletedAt.HasValue
                && q.CompletedAt.Value.Date == date.Date)
            .CountAsync();
    }

    public async Task<List<Quest>> GetCompletedQuestsInRangeAsync(Guid userId, DateTime from, DateTime to)
    {
        return await _context.Quests
            .Where(q => q.UserId == userId 
                && q.Status == QuestStatus.Done 
                && q.CompletedAt.HasValue
                && q.CompletedAt.Value >= from 
                && q.CompletedAt.Value <= to)
            .OrderBy(q => q.CompletedAt)
            .ToListAsync();
    }
}
