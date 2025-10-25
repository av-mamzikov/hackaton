namespace QuestLog.Application.DTOs;

public record AchievementDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    string Icon,
    DateTime? UnlockedAt
);
