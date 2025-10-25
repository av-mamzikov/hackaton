using QuestLog.Application.Interfaces;
using QuestLog.Domain.Entities;

namespace QuestLog.Application.Services;

public class AchievementService
{
    private readonly IAchievementRepository _achievementRepository;
    private readonly IQuestRepository _questRepository;

    public AchievementService(
        IAchievementRepository achievementRepository,
        IQuestRepository questRepository)
    {
        _achievementRepository = achievementRepository;
        _questRepository = questRepository;
    }

    public async Task<List<Achievement>> CheckAndUnlockAchievementsAsync(User user)
    {
        var newAchievements = new List<Achievement>();
        var now = DateTime.UtcNow;

        // First Quest
        if (!await _achievementRepository.HasUserAchievementAsync(user.Id, "FIRST_QUEST"))
        {
            var completedCount = (await _questRepository.GetByUserIdAsync(user.Id, "done")).Count;
            if (completedCount >= 1)
            {
                var achievement = await GetOrCreateAchievementAsync("FIRST_QUEST", "Первый квест", "Выполните свой первый квест", "🎯");
                await _achievementRepository.AddUserAchievementAsync(new UserAchievement
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    AchievementId = achievement.Id,
                    UnlockedAt = now
                });
                newAchievements.Add(achievement);
            }
        }

        // 5 Quests in a Day
        if (!await _achievementRepository.HasUserAchievementAsync(user.Id, "FIVE_PER_DAY"))
        {
            var todayCount = await _questRepository.GetCompletedCountForDateAsync(user.Id, DateTime.UtcNow.Date);
            if (todayCount >= 5)
            {
                var achievement = await GetOrCreateAchievementAsync("FIVE_PER_DAY", "5 за день", "Выполните 5 квестов за один день", "⚡");
                await _achievementRepository.AddUserAchievementAsync(new UserAchievement
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    AchievementId = achievement.Id,
                    UnlockedAt = now
                });
                newAchievements.Add(achievement);
            }
        }

        // 7-Day Streak
        if (!await _achievementRepository.HasUserAchievementAsync(user.Id, "STREAK_7"))
        {
            if (user.DailyStreak >= 7)
            {
                var achievement = await GetOrCreateAchievementAsync("STREAK_7", "Стрик-7", "Поддерживайте стрик 7 дней подряд", "🔥");
                await _achievementRepository.AddUserAchievementAsync(new UserAchievement
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    AchievementId = achievement.Id,
                    UnlockedAt = now
                });
                newAchievements.Add(achievement);
            }
        }

        // Epic Master
        if (!await _achievementRepository.HasUserAchievementAsync(user.Id, "EPIC_MASTER"))
        {
            var allQuests = await _questRepository.GetByUserIdAsync(user.Id, "done");
            var epicCount = allQuests.Count(q => q.Weight == QuestWeight.Epic);
            if (epicCount >= 3)
            {
                var achievement = await GetOrCreateAchievementAsync("EPIC_MASTER", "Эпик-мастер", "Выполните 3 эпических квеста", "👑");
                await _achievementRepository.AddUserAchievementAsync(new UserAchievement
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    AchievementId = achievement.Id,
                    UnlockedAt = now
                });
                newAchievements.Add(achievement);
            }
        }

        return newAchievements;
    }

    private async Task<Achievement> GetOrCreateAchievementAsync(string code, string name, string description, string icon)
    {
        var existing = await _achievementRepository.GetByCodeAsync(code);
        if (existing != null)
        {
            return existing;
        }

        var achievement = new Achievement
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = description,
            Icon = icon,
            CreatedAt = DateTime.UtcNow
        };

        return await _achievementRepository.CreateAsync(achievement);
    }
}
