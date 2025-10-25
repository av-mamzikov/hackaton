using QuestLog.Domain.Entities;

namespace QuestLog.Application.Services;

public class StreakService
{
    public void UpdateStreak(User user, DateTime completionDate)
    {
        user.UpdateStreak(completionDate);
    }
}
