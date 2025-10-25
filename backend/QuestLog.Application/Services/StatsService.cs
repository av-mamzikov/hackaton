using QuestLog.Application.DTOs;
using QuestLog.Application.Interfaces;

namespace QuestLog.Application.Services;

public class StatsService
{
    private readonly IQuestRepository _questRepository;

    public StatsService(IQuestRepository questRepository)
    {
        _questRepository = questRepository;
    }

    public async Task<StatsSummaryDto> GetStatsSummaryAsync(Guid userId, DateTime? from = null, DateTime? to = null)
    {
        var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
        var toDate = to ?? DateTime.UtcNow;

        var completedQuests = await _questRepository.GetCompletedQuestsInRangeAsync(userId, fromDate, toDate);

        // Daily stats
        var dailyStats = completedQuests
            .GroupBy(q => q.CompletedAt!.Value.Date)
            .Select(g => new DailyStatsDto(
                g.Key,
                g.Count(),
                g.Sum(q => q.CalculateReward().xp),
                g.Sum(q => q.CalculateReward().gold)
            ))
            .OrderBy(d => d.Date)
            .ToList();

        // Stats by tag
        var questsByTag = new Dictionary<string, int>();
        foreach (var quest in completedQuests)
        {
            foreach (var tag in quest.Tags)
            {
                if (!questsByTag.ContainsKey(tag))
                    questsByTag[tag] = 0;
                questsByTag[tag]++;
            }
        }

        // Stats by weight
        var questsByWeight = completedQuests
            .GroupBy(q => (int)q.Weight)
            .ToDictionary(g => g.Key, g => g.Count());

        return new StatsSummaryDto(dailyStats, questsByTag, questsByWeight);
    }
}
