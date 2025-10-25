using Microsoft.EntityFrameworkCore;
using QuestLog.Application.Interfaces;
using QuestLog.Domain.Entities;
using QuestLog.Infrastructure.Data;

namespace QuestLog.Infrastructure.Repositories;

public class AchievementRepository : IAchievementRepository
{
    private readonly QuestLogDbContext _context;

    public AchievementRepository(QuestLogDbContext context)
    {
        _context = context;
    }

    public async Task<List<Achievement>> GetAllAsync()
    {
        return await _context.Achievements.ToListAsync();
    }

    public async Task<Achievement?> GetByCodeAsync(string code)
    {
        return await _context.Achievements.FirstOrDefaultAsync(a => a.Code == code);
    }

    public async Task<Achievement> CreateAsync(Achievement achievement)
    {
        _context.Achievements.Add(achievement);
        await _context.SaveChangesAsync();
        return achievement;
    }

    public async Task<List<UserAchievement>> GetUserAchievementsAsync(Guid userId)
    {
        return await _context.UserAchievements
            .Include(ua => ua.Achievement)
            .Where(ua => ua.UserId == userId)
            .ToListAsync();
    }

    public async Task<UserAchievement> AddUserAchievementAsync(UserAchievement userAchievement)
    {
        _context.UserAchievements.Add(userAchievement);
        await _context.SaveChangesAsync();
        return userAchievement;
    }

    public async Task<bool> HasUserAchievementAsync(Guid userId, string achievementCode)
    {
        return await _context.UserAchievements
            .AnyAsync(ua => ua.UserId == userId && ua.Achievement.Code == achievementCode);
    }
}
