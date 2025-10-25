using QuestLog.Application.DTOs;
using QuestLog.Application.Interfaces;
using QuestLog.Domain.Entities;

namespace QuestLog.Application.Services;

public class QuestService
{
    private readonly IQuestRepository _questRepository;
    private readonly IUserRepository _userRepository;
    private readonly RewardService _rewardService;
    private readonly StreakService _streakService;
    private readonly AchievementService _achievementService;

    public QuestService(
        IQuestRepository questRepository,
        IUserRepository userRepository,
        RewardService rewardService,
        StreakService streakService,
        AchievementService achievementService)
    {
        _questRepository = questRepository;
        _userRepository = userRepository;
        _rewardService = rewardService;
        _streakService = streakService;
        _achievementService = achievementService;
    }

    public async Task<QuestDto> CreateQuestAsync(Guid userId, CreateQuestDto dto)
    {
        var quest = new Quest
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = dto.Title,
            Description = dto.Description,
            Status = ParseStatus(dto.Status),
            Weight = ParseWeight(dto.Weight),
            Tags = dto.Tags ?? new List<string>(),
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        var created = await _questRepository.CreateAsync(quest);
        return MapToDto(created);
    }

    public async Task<List<QuestDto>> GetQuestsAsync(Guid userId, string? status = null, string? tag = null)
    {
        var quests = await _questRepository.GetByUserIdAsync(userId, status, tag);
        return quests.Select(MapToDto).ToList();
    }

    public async Task<QuestDto?> GetQuestByIdAsync(Guid questId)
    {
        var quest = await _questRepository.GetByIdAsync(questId);
        return quest == null ? null : MapToDto(quest);
    }

    public async Task<QuestDto?> UpdateQuestAsync(Guid questId, UpdateQuestDto dto)
    {
        var quest = await _questRepository.GetByIdAsync(questId);
        if (quest == null) return null;

        if (dto.Title != null) quest.Title = dto.Title;
        if (dto.Description != null) quest.Description = dto.Description;
        if (dto.Status != null) quest.Status = ParseStatus(dto.Status);
        if (dto.Weight.HasValue) quest.Weight = ParseWeight(dto.Weight.Value);
        if (dto.Tags != null) quest.Tags = dto.Tags;
        if (dto.DueDate.HasValue) quest.DueDate = dto.DueDate;

        quest.UpdatedAt = DateTime.UtcNow;

        await _questRepository.UpdateAsync(quest);
        return MapToDto(quest);
    }

    public async Task<CompleteQuestResultDto?> CompleteQuestAsync(Guid questId)
    {
        var quest = await _questRepository.GetByIdAsync(questId);
        if (quest == null || !quest.CanComplete()) return null;

        var user = await _userRepository.GetByIdAsync(quest.UserId);
        if (user == null) return null;

        var completionTime = DateTime.UtcNow;

        // Complete the quest (idempotent)
        quest.Complete(completionTime);

        // Get quests completed today (before this one)
        var questsCompletedToday = await _questRepository.GetCompletedCountForDateAsync(user.Id, completionTime.Date);

        // Calculate and apply rewards
        var (xp, gold) = _rewardService.CalculateReward(quest, questsCompletedToday);
        _rewardService.ApplyReward(user, xp, gold);

        // Update streak
        _streakService.UpdateStreak(user, completionTime);

        // Save changes
        await _questRepository.UpdateAsync(quest);
        await _userRepository.UpdateAsync(user);

        // Check achievements
        var newAchievements = await _achievementService.CheckAndUnlockAchievementsAsync(user);

        return new CompleteQuestResultDto(
            MapToDto(quest),
            MapUserToDto(user),
            xp,
            gold,
            newAchievements.Select(a => new AchievementDto(a.Id, a.Code, a.Name, a.Description, a.Icon, completionTime)).ToList()
        );
    }

    public async Task<bool> DeleteQuestAsync(Guid questId)
    {
        var quest = await _questRepository.GetByIdAsync(questId);
        if (quest == null) return false;

        await _questRepository.DeleteAsync(questId);
        return true;
    }

    private static QuestDto MapToDto(Quest quest)
    {
        return new QuestDto(
            quest.Id,
            quest.Title,
            quest.Description,
            quest.Status.ToString().ToLowerInvariant(),
            (int)quest.Weight,
            quest.Tags,
            quest.DueDate,
            quest.CompletedAt,
            quest.CreatedAt
        );
    }

    private static UserProfileDto MapUserToDto(User user)
    {
        return new UserProfileDto(
            user.Id,
            user.XpTotal,
            user.GoldTotal,
            user.DailyStreak,
            user.CurrentLevel,
            user.XpProgressInCurrentLevel,
            user.XpRequiredForNextLevel
        );
    }

    private static QuestStatus ParseStatus(string status)
    {
        return status.ToLowerInvariant() switch
        {
            "planned" => QuestStatus.Planned,
            "in_progress" => QuestStatus.InProgress,
            "done" => QuestStatus.Done,
            "archived" => QuestStatus.Archived,
            _ => QuestStatus.Planned
        };
    }

    private static QuestWeight ParseWeight(int weight)
    {
        return weight switch
        {
            1 => QuestWeight.Trivial,
            2 => QuestWeight.Easy,
            3 => QuestWeight.Medium,
            5 => QuestWeight.Hard,
            8 => QuestWeight.Epic,
            _ => QuestWeight.Medium
        };
    }
}
