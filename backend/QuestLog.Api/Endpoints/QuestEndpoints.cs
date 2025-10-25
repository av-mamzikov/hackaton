using QuestLog.Application.DTOs;
using QuestLog.Application.Services;

namespace QuestLog.Api.Endpoints;

public static class QuestEndpoints
{
    public static void MapQuestEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/quests");

        group.MapGet("", async (HttpContext context, QuestService questService, string? status = null, string? tag = null) =>
        {
            var userId = (Guid)context.Items["UserId"]!;
            var quests = await questService.GetQuestsAsync(userId, status, tag);
            return Results.Ok(quests);
        })
        .WithName("GetQuests")
        .WithOpenApi();

        group.MapGet("/{id:guid}", async (HttpContext context, QuestService questService, Guid id) =>
        {
            var quest = await questService.GetQuestByIdAsync(id);
            
            if (quest == null)
                return Results.NotFound();

            return Results.Ok(quest);
        })
        .WithName("GetQuestById")
        .WithOpenApi();

        group.MapPost("", async (HttpContext context, QuestService questService, CreateQuestDto dto) =>
        {
            var userId = (Guid)context.Items["UserId"]!;
            var quest = await questService.CreateQuestAsync(userId, dto);
            return Results.Created($"/api/quests/{quest.Id}", quest);
        })
        .WithName("CreateQuest")
        .WithOpenApi();

        group.MapPatch("/{id:guid}", async (HttpContext context, QuestService questService, Guid id, UpdateQuestDto dto) =>
        {
            var quest = await questService.UpdateQuestAsync(id, dto);
            
            if (quest == null)
                return Results.NotFound();

            return Results.Ok(quest);
        })
        .WithName("UpdateQuest")
        .WithOpenApi();

        group.MapPost("/{id:guid}/complete", async (HttpContext context, QuestService questService, Guid id) =>
        {
            var result = await questService.CompleteQuestAsync(id);
            
            if (result == null)
                return Results.NotFound();

            return Results.Ok(result);
        })
        .WithName("CompleteQuest")
        .WithOpenApi();

        group.MapDelete("/{id:guid}", async (HttpContext context, QuestService questService, Guid id) =>
        {
            var success = await questService.DeleteQuestAsync(id);
            
            if (!success)
                return Results.NotFound();

            return Results.NoContent();
        })
        .WithName("DeleteQuest")
        .WithOpenApi();
    }
}
