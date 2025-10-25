namespace QuestLog.Application.DTOs;

public record QuestDto(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    int Weight,
    List<string> Tags,
    DateTime? DueDate,
    DateTime? CompletedAt,
    DateTime CreatedAt
);

public record CreateQuestDto(
    string Title,
    string? Description,
    string Status,
    int Weight,
    List<string> Tags,
    DateTime? DueDate
);

public record UpdateQuestDto(
    string? Title,
    string? Description,
    string? Status,
    int? Weight,
    List<string>? Tags,
    DateTime? DueDate
);

public record CompleteQuestResultDto(
    QuestDto Quest,
    UserProfileDto UserProfile,
    int XpEarned,
    int GoldEarned,
    List<AchievementDto> NewAchievements
);
