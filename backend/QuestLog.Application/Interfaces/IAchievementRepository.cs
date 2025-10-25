using QuestLog.Domain.Entities;

namespace QuestLog.Application.Interfaces;

public interface IAchievementRepository
{
    Task<List<Achievement>> GetAllAsync();
    Task<Achievement?> GetByCodeAsync(string code);
    Task<Achievement> CreateAsync(Achievement achievement);
    Task<List<UserAchievement>> GetUserAchievementsAsync(Guid userId);
    Task<UserAchievement> AddUserAchievementAsync(UserAchievement userAchievement);
    Task<bool> HasUserAchievementAsync(Guid userId, string achievementCode);
}
