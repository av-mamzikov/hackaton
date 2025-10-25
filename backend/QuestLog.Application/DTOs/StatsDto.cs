namespace QuestLog.Application.DTOs;

public record StatsSummaryDto(
    List<DailyStatsDto> DailyStats,
    Dictionary<string, int> QuestsByTag,
    Dictionary<int, int> QuestsByWeight
);

public record DailyStatsDto(
    DateTime Date,
    int QuestsCompleted,
    int XpEarned,
    int GoldEarned
);
