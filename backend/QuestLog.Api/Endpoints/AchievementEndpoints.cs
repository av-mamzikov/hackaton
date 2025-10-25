using QuestLog.Application.DTOs;
using QuestLog.Application.Interfaces;
using QuestLog.Application.Services;

namespace QuestLog.Api.Endpoints;

public static class AchievementEndpoints
{
    public static void MapAchievementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/achievements");

        group.MapGet("", async (HttpContext context, IAchievementRepository achievementRepository) =>
        {
            var userId = (Guid)context.Items["UserId"]!;
            var userAchievements = await achievementRepository.GetUserAchievementsAsync(userId);
            var allAchievements = await achievementRepository.GetAllAsync();

            var result = allAchievements.Select(a =>
            {
                var userAchievement = userAchievements.FirstOrDefault(ua => ua.AchievementId == a.Id);
                return new AchievementDto(
                    a.Id,
                    a.Code,
                    a.Name,
                    a.Description,
                    a.Icon,
                    userAchievement?.UnlockedAt
                );
            }).ToList();

            return Results.Ok(result);
        })
        .WithName("GetAchievements")
        .WithOpenApi();

        group.MapPost("/recheck", async (HttpContext context, AchievementService achievementService, IUserRepository userRepository) =>
        {
            var userId = (Guid)context.Items["UserId"]!;
            var user = await userRepository.GetByIdAsync(userId);
            
            if (user == null)
                return Results.NotFound();

            var newAchievements = await achievementService.CheckAndUnlockAchievementsAsync(user);
            
            return Results.Ok(new { newAchievements = newAchievements.Select(a => new AchievementDto(
                a.Id,
                a.Code,
                a.Name,
                a.Description,
                a.Icon,
                DateTime.UtcNow
            )).ToList() });
        })
        .WithName("RecheckAchievements")
        .WithOpenApi();
    }
}
