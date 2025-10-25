namespace QuestLog.Domain.Entities;

public class Quest
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public QuestStatus Status { get; set; } = QuestStatus.Planned;
    public QuestWeight Weight { get; set; } = QuestWeight.Medium;
    public List<string> Tags { get; set; } = new();
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public User User { get; set; } = null!;

    public (int xp, int gold) CalculateReward()
    {
        var baseXp = Weight switch
        {
            QuestWeight.Trivial => 10,
            QuestWeight.Easy => 20,
            QuestWeight.Medium => 30,
            QuestWeight.Hard => 50,
            QuestWeight.Epic => 80,
            _ => 30
        };

        var baseGold = Weight switch
        {
            QuestWeight.Trivial => 5,
            QuestWeight.Easy => 10,
            QuestWeight.Medium => 15,
            QuestWeight.Hard => 25,
            QuestWeight.Epic => 40,
            _ => 15
        };

        return (baseXp, baseGold);
    }

    public void Complete(DateTime completionTime)
    {
        if (Status == QuestStatus.Done)
        {
            // Idempotent - already completed
            return;
        }

        Status = QuestStatus.Done;
        CompletedAt = completionTime;
        UpdatedAt = completionTime;
    }

    public bool CanComplete()
    {
        return Status != QuestStatus.Done && Status != QuestStatus.Archived && !IsDeleted;
    }
}

public enum QuestStatus
{
    Planned,
    InProgress,
    Done,
    Archived
}

public enum QuestWeight
{
    Trivial = 1,
    Easy = 2,
    Medium = 3,
    Hard = 5,
    Epic = 8
}
