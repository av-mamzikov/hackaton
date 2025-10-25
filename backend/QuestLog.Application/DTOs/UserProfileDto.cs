namespace QuestLog.Application.DTOs;

public record UserProfileDto(
    Guid Id,
    int XpTotal,
    int GoldTotal,
    int DailyStreak,
    int CurrentLevel,
    int XpProgressInCurrentLevel,
    int XpRequiredForNextLevel
);
