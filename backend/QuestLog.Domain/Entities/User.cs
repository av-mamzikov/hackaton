namespace QuestLog.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public int XpTotal { get; set; }
    public int GoldTotal { get; set; }
    public int DailyStreak { get; set; }
    public DateTime? LastCompletionDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Quest> Quests { get; set; } = new List<Quest>();
    public ICollection<UserAchievement> UserAchievements { get; set; } = new List<UserAchievement>();

    public int CurrentLevel => CalculateLevel(XpTotal);

    public int XpForCurrentLevel => CalculateXpForLevel(CurrentLevel);

    public int XpForNextLevel => CalculateXpForLevel(CurrentLevel + 1);

    public int XpProgressInCurrentLevel => XpTotal - XpForCurrentLevel;

    public int XpRequiredForNextLevel => XpForNextLevel - XpForCurrentLevel;

    private static int CalculateLevel(int xp)
    {
        // Simple progression: level = floor(sqrt(xp / 100))
        return (int)Math.Floor(Math.Sqrt(xp / 100.0));
    }

    private static int CalculateXpForLevel(int level)
    {
        // Inverse: xp = level^2 * 100
        return level * level * 100;
    }

    public void UpdateStreak(DateTime completionDate)
    {
        if (LastCompletionDate == null)
        {
            DailyStreak = 1;
        }
        else
        {
            var daysDiff = (completionDate.Date - LastCompletionDate.Value.Date).Days;
            
            if (daysDiff == 1)
            {
                // Consecutive day
                DailyStreak++;
            }
            else if (daysDiff == 0)
            {
                // Same day, no change
                return;
            }
            else
            {
                // Streak broken
                DailyStreak = 1;
            }
        }

        LastCompletionDate = completionDate;
    }
}
