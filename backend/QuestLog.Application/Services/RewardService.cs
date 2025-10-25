using QuestLog.Domain.Entities;

namespace QuestLog.Application.Services;

public class RewardService
{
    public (int xp, int gold) CalculateReward(Quest quest, int questsCompletedToday)
    {
        var (baseXp, baseGold) = quest.CalculateReward();

        // Apply daily bonus after 3+ quests
        if (questsCompletedToday >= 3)
        {
            baseXp = (int)(baseXp * 1.2); // 20% bonus
            baseGold = (int)(baseGold * 1.2);
        }

        return (baseXp, baseGold);
    }

    public void ApplyReward(User user, int xp, int gold)
    {
        user.XpTotal += xp;
        user.GoldTotal += gold;
        user.UpdatedAt = DateTime.UtcNow;
    }
}
